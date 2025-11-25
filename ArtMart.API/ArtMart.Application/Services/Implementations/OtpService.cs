using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Infrastructure.Repositories.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class OtpService : IOtpService
    {
        private readonly IMemoryCache _cache;
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<OtpService> _logger;
        private readonly IValidator<SendOtpDto> _sendOtpValidator;
        private readonly IValidator<VerifyOtpDto> _verifyOtpValidator;

        public OtpService(IMemoryCache cache, IEmailService emailService, IUserRepository userRepository, ILogger<OtpService> logger,
            IValidator<SendOtpDto> sendOtpValidator, IValidator<VerifyOtpDto> verifyOtpValidator)
        {
            _cache = cache;
            _emailService = emailService;
            _userRepository = userRepository;
            _logger = logger;
            _sendOtpValidator = sendOtpValidator;
            _verifyOtpValidator = verifyOtpValidator;
        }

        public async Task<BoolDto> SendOtpAsync(SendOtpDto dto)
        {
            var validationResult = await _sendOtpValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("OTP send validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                return new BoolDto { Value = false };
            }

            // Sanitize email input for security
            var sanitizedEmail = SecurityHelper.SanitizeInput(dto.Email);
            dto.Email = sanitizedEmail;
            var purposeString = dto.Purpose.ToString().ToLower().Replace("passwordreset", "password_reset");

            var user = await _userRepository.GetByEmailAsync(sanitizedEmail);
            
            // Check if email is registered for password_reset and login purposes
            if (purposeString == "password_reset" || purposeString == "login")
            {
                if (user == null)
                {
                    _logger.LogWarning("OTP request for unregistered email: {Email} with purpose: {Purpose}", dto.Email, purposeString);
                    return new BoolDto { Value = false };
                }
            }
            // Check if email already exists for registration purpose
            else if (purposeString == "registration")
            {
                if (user != null)
                {
                    _logger.LogWarning("OTP request for already registered email: {Email} with purpose: {Purpose}", dto.Email, purposeString);
                    return new BoolDto { Value = false };
                }
            }

            var otp = GenerateOtp();
            var cacheKey = $"otp_{sanitizedEmail}_{purposeString}";
            
            _logger.LogInformation("Generating OTP - Email: {Email}, Purpose: {Purpose}, CacheKey: {CacheKey}, OTP: {OTP}", 
                sanitizedEmail, purposeString, cacheKey, otp);
            
            _cache.Set(cacheKey, otp, TimeSpan.FromMinutes(5));
            _logger.LogInformation("OTP {OTP} cached with key: {CacheKey}", otp, cacheKey);

            var emailDto = new EmailDto
            {
                To = dto.Email,
                Subject = GetEmailSubject(purposeString),
                Body = GetEmailBody(purposeString, otp),
                IsHtml = true
            };

            var emailResult = await _emailService.SendEmailAsync(emailDto);
            _logger.LogInformation("Email send result: {Result} for OTP {OTP} to {Email}", emailResult.Value, otp, dto.Email);

            return emailResult;
        }

        public async Task<BoolDto> VerifyOtpAsync(VerifyOtpDto dto)
        {
            var validationResult = await _verifyOtpValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("OTP verification validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                return new BoolDto { Value = false };
            }

            // Sanitize email to match the one used during OTP generation
            var sanitizedEmail = SecurityHelper.SanitizeInput(dto.Email);
            var purposeString = dto.Purpose.ToString().ToLower().Replace("passwordreset", "password_reset");
            var cacheKey = $"otp_{sanitizedEmail}_{purposeString}";
            var cachedOtp = _cache.Get<string>(cacheKey);

            _logger.LogInformation("OTP verification attempt - Email: {Email}, Purpose: {Purpose}, CacheKey: {CacheKey}, ProvidedOTP: {ProvidedOTP}, CachedOTP: {CachedOTP}", 
                sanitizedEmail, purposeString, cacheKey, dto.Code, cachedOtp ?? "NULL");

            if (cachedOtp == null)
            {
                _logger.LogWarning("OTP not found in cache for key: {CacheKey}", cacheKey);
                return new BoolDto { Value = false };
            }

            // Trim whitespace from both OTPs for comparison
            var providedOtp = dto.Code?.Trim();
            var storedOtp = cachedOtp?.Trim();

            if (storedOtp != providedOtp)
            {
                _logger.LogWarning("OTP mismatch - Expected: '{Expected}', Provided: '{Provided}'", storedOtp, providedOtp);
                return new BoolDto { Value = false };
            }

            _cache.Remove(cacheKey);
            _logger.LogInformation("OTP verified successfully for email: {Email}", sanitizedEmail);
            return new BoolDto { Value = true };
        }

        private static string GenerateOtp()
        {
            // Use SecurityHelper for more secure random number generation
            var secureToken = SecurityHelper.GenerateSecureToken(4);
            var hash = secureToken.GetHashCode();
            var otp = Math.Abs(hash % 900000) + 100000; // Ensure 6-digit number
            return otp.ToString();
        }

        private static string GetEmailSubject(string purpose)
        {
            return purpose switch
            {
                "registration" => "ArtMart - Email Verification",
                "login" => "ArtMart - Login Verification",
                "password_reset" => "ArtMart - Password Reset",
                _ => "ArtMart - Verification Code"
            };
        }

        private static string GetEmailBody(string purpose, string otp)
        {
            var action = purpose switch
            {
                "registration" => "complete your registration",
                "login" => "login to your account",
                "password_reset" => "reset your password",
                _ => "verify your email"
            };

            return $@"
                <h2>ArtMart Verification Code</h2>
                <p>Your verification code to {action} is:</p>
                <h1 style='color: #007bff; font-size: 32px; letter-spacing: 5px;'>{otp}</h1>
                <p>This code will expire in 5 minutes.</p>
                <p>If you didn't request this, please ignore this email.</p>
            ";
        }
    }
}