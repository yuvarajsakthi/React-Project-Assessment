using ArtMart.Application.Constants;
using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ArtMart.Application.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly IValidator<ArtistRegistrationDto> _artistValidator;
        private readonly IValidator<BidderRegistrationDto> _bidderValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IOtpService _otpService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IEmailService _emailService;

        public AuthService(IUserRepository userRepository, IMapper mapper, IConfiguration configuration, ILogger<AuthService> logger,
            IValidator<ArtistRegistrationDto> artistValidator, IValidator<BidderRegistrationDto> bidderValidator, IValidator<LoginDto> loginValidator, IOtpService otpService, IRefreshTokenService refreshTokenService, IEmailService emailService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
            _logger = logger;
            _artistValidator = artistValidator;
            _bidderValidator = bidderValidator;
            _loginValidator = loginValidator;
            _otpService = otpService;
            _refreshTokenService = refreshTokenService;
            _emailService = emailService;
        }

        public async Task<RegistrationResponseDto> RegisterArtistAsync(ArtistRegistrationDto dto)
        {
            _logger.LogInformation(ServiceConstants.LogMessages.AttemptingArtistRegistration, dto.Email);
            return await RegisterUserAsync(dto, _artistValidator, "Artist");
        }

        public async Task<RegistrationResponseDto> RegisterBidderAsync(BidderRegistrationDto dto)
        {
            _logger.LogInformation(ServiceConstants.LogMessages.AttemptingBidderRegistration, dto.Email);
            return await RegisterUserAsync(dto, _bidderValidator, "Bidder");
        }

        /// <summary>
        /// Common registration logic for both artists and bidders
        /// </summary>
        private async Task<RegistrationResponseDto> RegisterUserAsync<T>(
            T dto, 
            IValidator<T> validator, 
            string userType) where T : class
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                _logger.LogWarning("{UserType} registration validation failed: {Errors}", userType, errors);
                return new RegistrationResponseDto { Success = false, Message = errors };
            }

            var email = GetEmailFromDto(dto);
            var password = GetPasswordFromDto(dto);
            
            if (await _userRepository.ExistsAsync(u => u.Email == email))
            {
                _logger.LogWarning("Registration failed - email already exists: {Email}", email);
                return new RegistrationResponseDto { Success = false, Message = AppConstants.ErrorMessages.EmailAlreadyExists };
            }

            // Check gallery name uniqueness for artist registration
            if (dto is ArtistRegistrationDto artistDto && !string.IsNullOrEmpty(artistDto.GalleryName))
            {
                var formattedGalleryName = $"{artistDto.GalleryName}'s Gallery";
                if (!await _userRepository.IsGalleryNameUniqueAsync(formattedGalleryName))
                {
                    _logger.LogWarning("Registration failed - gallery name already exists: {GalleryName}", formattedGalleryName);
                    return new RegistrationResponseDto { Success = false, Message = ValidationConstants.ErrorMessages.GalleryNameNotUnique };
                }
            }

            var user = _mapper.Map<User>(dto);
            user.UserId = Guid.NewGuid();
            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTimeHelper.UtcNow;
            
            SanitizeUserInput(user);
            
            // Format gallery name with "'s Gallery" suffix for artists (after sanitization)
            if (dto is ArtistRegistrationDto && !string.IsNullOrEmpty(user.GalleryName))
            {
                user.GalleryName = $"{user.GalleryName}'s Gallery";
            }

            var createdUser = await _userRepository.AddAsync(user);
            var userDto = _mapper.Map<UserDto>(createdUser);

            // Send credentials email
            try
            {
                var credentialsEmailDto = new RegistrationCredentialsEmailDto
                {
                    Email = email,
                    UserName = $"{createdUser.FirstName} {createdUser.LastName}",
                    Password = password,
                    Role = createdUser.Role,
                    GalleryName = createdUser.GalleryName
                };
                
                await _emailService.SendRegistrationCredentialsEmailAsync(credentialsEmailDto);
                _logger.LogInformation("Registration credentials email sent to: {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send registration credentials email to: {Email}", email);
                // Don't fail registration if email fails
            }

            _logger.LogInformation("{UserType} registered successfully with ID: {UserId}", userType, createdUser.UserId);
            
            return new RegistrationResponseDto
            {
                Success = true,
                Message = $"{userType} registered successfully",
                User = userDto
            };
        }

        /// <summary>
        /// Sanitizes user input for security
        /// </summary>
        private static void SanitizeUserInput(User user)
        {
            user.FirstName = SecurityHelper.SanitizeInput(user.FirstName);
            user.LastName = SecurityHelper.SanitizeInput(user.LastName);
            if (!string.IsNullOrEmpty(user.GalleryName))
                user.GalleryName = SecurityHelper.SanitizeInput(user.GalleryName);
        }

        /// <summary>
        /// Extracts email from registration DTO using reflection
        /// </summary>
        private static string GetEmailFromDto<T>(T dto) where T : class
        {
            var emailProperty = typeof(T).GetProperty("Email");
            return emailProperty?.GetValue(dto)?.ToString() ?? throw new InvalidOperationException("Email property not found");
        }

        /// <summary>
        /// Extracts password from registration DTO using reflection
        /// </summary>
        private static string GetPasswordFromDto<T>(T dto) where T : class
        {
            var passwordProperty = typeof(T).GetProperty("Password");
            return passwordProperty?.GetValue(dto)?.ToString() ?? throw new InvalidOperationException("Password property not found");
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            _logger.LogInformation(ServiceConstants.LogMessages.LoginAttempt, dto.Email);
            
            var validationResult = await _loginValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                _logger.LogWarning(ServiceConstants.LogMessages.LoginValidationFailed, errors);
                throw new UnauthorizedAccessException(errors);
            }
            
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Failed login attempt for email: {Email}", dto.Email);
                throw new UnauthorizedAccessException(AppConstants.ErrorMessages.InvalidCredentials);
            }

            return await CreateLoginResponse(user);
        }

        /// <summary>
        /// Creates a standardized login response with tokens
        /// </summary>
        private async Task<LoginResponseDto> CreateLoginResponse(User user)
        {
            var userDto = _mapper.Map<UserDto>(user);
            var tokenDto = await GenerateJwtTokenAsync(userDto);
            
            var refreshToken = _refreshTokenService.GenerateRefreshToken(user.UserId);
            _refreshTokenService.StoreRefreshToken(user.UserId, refreshToken);

            _logger.LogInformation("Successful login for user: {UserId}", user.UserId);
            
            return new LoginResponseDto 
            { 
                Token = tokenDto.Value, 
                RefreshToken = refreshToken, 
                User = userDto 
            };
        }

        public Task<StringDto> GenerateJwtTokenAsync(UserDto user)
        {
            var secretKey = _configuration[AppConstants.JwtSettings.SecretKey] 
                ?? throw new InvalidOperationException("JWT secret key not configured");
            
            var issuer = _configuration[AppConstants.JwtSettings.Issuer]
                ?? throw new InvalidOperationException("JWT issuer not configured");
            
            var audience = _configuration[AppConstants.JwtSettings.Audience]
                ?? throw new InvalidOperationException("JWT audience not configured");
            
            if (!int.TryParse(_configuration[AppConstants.JwtSettings.ExpiryInMinutes], out var expiryMinutes))
                throw new InvalidOperationException("JWT expiry minutes not configured or invalid");
            
            var token = JwtHelper.GenerateToken(
                user.UserId.ToString(),
                user.Email,
                user.Role.ToString(),
                secretKey,
                expiryMinutes,
                issuer,
                audience
            );

            return Task.FromResult(_mapper.Map<StringDto>(token));
        }

        public async Task<RegistrationResponseDto> RegisterArtistWithOtpAsync(ArtistRegistrationDto dto)
        {
            if (!await ValidateOtpIfProvided(dto.Email, dto.OtpCode, OtpPurpose.Registration))
                return new RegistrationResponseDto { Success = false, Message = AppConstants.ErrorMessages.InvalidOrExpiredOtp };

            return await RegisterArtistAsync(dto);
        }

        public async Task<RegistrationResponseDto> RegisterBidderWithOtpAsync(BidderRegistrationDto dto)
        {
            if (!await ValidateOtpIfProvided(dto.Email, dto.OtpCode, OtpPurpose.Registration))
                return new RegistrationResponseDto { Success = false, Message = AppConstants.ErrorMessages.InvalidOrExpiredOtp };

            return await RegisterBidderAsync(dto);
        }

        /// <summary>
        /// Validates OTP if provided, returns true if no OTP or valid OTP
        /// </summary>
        private async Task<bool> ValidateOtpIfProvided(string email, string? otpCode, OtpPurpose purpose)
        {
            if (string.IsNullOrEmpty(otpCode))
                return false; // OTP is required for registration

            var otpValid = await _otpService.VerifyOtpAsync(new VerifyOtpDto 
            { 
                Email = email, 
                Code = otpCode, 
                Purpose = purpose 
            });

            return otpValid.Value;
        }

        public async Task<LoginResponseDto> LoginWithOtpAsync(LoginWithOtpDto dto)
        {
            var otpValid = await _otpService.VerifyOtpAsync(new VerifyOtpDto 
            { 
                Email = dto.Email, 
                Code = dto.OtpCode, 
                Purpose = OtpPurpose.Login 
            });

            if (!otpValid.Value)
                throw new UnauthorizedAccessException(AppConstants.ErrorMessages.InvalidOrExpiredOtp);

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                throw new UnauthorizedAccessException(AppConstants.ErrorMessages.UserNotFound);

            return await CreateLoginResponse(user);
        }

        public async Task<BoolDto> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var otpValid = await _otpService.VerifyOtpAsync(new VerifyOtpDto 
            { 
                Email = dto.Email, 
                Code = dto.OtpCode, 
                Purpose = OtpPurpose.PasswordReset 
            });

            if (!otpValid.Value)
                return _mapper.Map<BoolDto>(false);

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return _mapper.Map<BoolDto>(false);

            user.PasswordHash = HashPassword(dto.NewPassword);
            await _userRepository.UpdateAsync(user);

            return _mapper.Map<BoolDto>(true);
        }

        public async Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
        {
            // Extract user ID from refresh token (stored as base64)
            var refreshTokenBytes = Convert.FromBase64String(dto.RefreshToken);
            var userId = new Guid(refreshTokenBytes.Take(16).ToArray());

            if (!_refreshTokenService.ValidateRefreshToken(userId, dto.RefreshToken))
                throw new UnauthorizedAccessException(AppConstants.ErrorMessages.InvalidOrExpiredRefreshToken);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new UnauthorizedAccessException(AppConstants.ErrorMessages.UserNotFound);

            var userDto = _mapper.Map<UserDto>(user);
            var newTokenDto = await GenerateJwtTokenAsync(userDto);
            var newRefreshToken = _refreshTokenService.GenerateRefreshToken(userId);
            
            _refreshTokenService.StoreRefreshToken(userId, newRefreshToken);

            return new TokenResponseDto 
            { 
                Token = newTokenDto.Value, 
                RefreshToken = newRefreshToken 
            };
        }

        private static string HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[ServiceConstants.Security.SaltSize];
            rng.GetBytes(salt);
            
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, ServiceConstants.Security.Pbkdf2Iterations, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(ServiceConstants.Security.HashSize);
            
            var hashBytes = new byte[ServiceConstants.Security.TotalHashSize];
            Array.Copy(salt, 0, hashBytes, 0, ServiceConstants.Security.SaltSize);
            Array.Copy(hash, 0, hashBytes, ServiceConstants.Security.SaltSize, ServiceConstants.Security.HashSize);
            
            return Convert.ToBase64String(hashBytes);
        }

        private static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                var hashBytes = Convert.FromBase64String(hashedPassword);
                
                if (hashBytes.Length != ServiceConstants.Security.TotalHashSize)
                    return false;
                    
                var salt = new byte[ServiceConstants.Security.SaltSize];
                Array.Copy(hashBytes, 0, salt, 0, ServiceConstants.Security.SaltSize);
                
                using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, ServiceConstants.Security.Pbkdf2Iterations, HashAlgorithmName.SHA256);
                var hash = pbkdf2.GetBytes(ServiceConstants.Security.HashSize);
                
                for (int i = 0; i < ServiceConstants.Security.HashSize; i++)
                {
                    if (hashBytes[i + ServiceConstants.Security.SaltSize] != hash[i])
                        return false;
                }
                return true;
            }
            catch (FormatException)
            {
                // Handle case where password is not properly hashed (e.g., plain text)
                return false;
            }
        }
    }
}