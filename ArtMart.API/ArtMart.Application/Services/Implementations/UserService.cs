using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IMapper mapper, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponseDto<UserDto>> UpdateArtistProfileAsync(IdDto userId, UpdateArtistProfileDto dto)
        {
            try
            {
                var userIdGuid = _mapper.Map<Guid>(userId);
                var user = await _userRepository.GetByIdAsync(userIdGuid);
                if (user == null || !user.IsArtist)
                    return ApiResponseDto<UserDto>.ErrorResponse("Artist not found");

                if (!string.IsNullOrEmpty(dto.PhoneNumber) && dto.PhoneNumber != user.PhoneNumber)
                {
                    if (!await _userRepository.IsPhoneNumberUniqueAsync(dto.PhoneNumber))
                        return ApiResponseDto<UserDto>.ErrorResponse("Phone number is already registered");
                }

                if (!string.IsNullOrEmpty(dto.GalleryName))
                {
                    var formattedGalleryName = $"{dto.GalleryName}'s Gallery";
                    if (formattedGalleryName != user.GalleryName && !await _userRepository.IsGalleryNameUniqueAsync(formattedGalleryName))
                        return ApiResponseDto<UserDto>.ErrorResponse("Gallery name is already taken");
                    user.GalleryName = formattedGalleryName;
                }

                user.FirstName = SecurityHelper.SanitizeInput(dto.FirstName);
                user.LastName = SecurityHelper.SanitizeInput(dto.LastName);
                user.PhoneNumber = dto.PhoneNumber;
                user.UpiId = dto.UpiId;

                if (dto.ProfileImage != null)
                {
                    using var memoryStream = new MemoryStream();
                    await dto.ProfileImage.CopyToAsync(memoryStream);
                    user.UserImage = memoryStream.ToArray();
                }

                await _userRepository.UpdateAsync(user);
                var userDto = _mapper.Map<UserDto>(user);
                return ApiResponseDto<UserDto>.SuccessResponse(userDto, "Artist profile updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update artist profile for user {UserId}", userId.Id);
                return ApiResponseDto<UserDto>.ErrorResponse("Failed to update artist profile");
            }
        }

        public async Task<ApiResponseDto<UserDto>> UpdateBidderProfileAsync(IdDto userId, UpdateBidderProfileDto dto)
        {
            try
            {
                var userIdGuid = _mapper.Map<Guid>(userId);
                var user = await _userRepository.GetByIdAsync(userIdGuid);
                if (user == null || !user.IsBidder)
                    return ApiResponseDto<UserDto>.ErrorResponse("Bidder not found");

                if (!string.IsNullOrEmpty(dto.PhoneNumber) && dto.PhoneNumber != user.PhoneNumber)
                {
                    if (!await _userRepository.IsPhoneNumberUniqueAsync(dto.PhoneNumber))
                        return ApiResponseDto<UserDto>.ErrorResponse("Phone number is already registered");
                }

                user.FirstName = SecurityHelper.SanitizeInput(dto.FirstName);
                user.LastName = SecurityHelper.SanitizeInput(dto.LastName);
                user.PhoneNumber = dto.PhoneNumber;
                user.UpiId = dto.UpiId;

                if (dto.ProfileImage != null)
                {
                    using var memoryStream = new MemoryStream();
                    await dto.ProfileImage.CopyToAsync(memoryStream);
                    user.UserImage = memoryStream.ToArray();
                }

                await _userRepository.UpdateAsync(user);
                var userDto = _mapper.Map<UserDto>(user);
                return ApiResponseDto<UserDto>.SuccessResponse(userDto, "Bidder profile updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update bidder profile for user {UserId}", userId.Id);
                return ApiResponseDto<UserDto>.ErrorResponse("Failed to update bidder profile");
            }
        }

        public async Task<ApiResponseDto<UserDto>> GetUserByIdAsync(IdDto userId)
        {
            try
            {
                var userIdGuid = _mapper.Map<Guid>(userId);
                var user = await _userRepository.GetByIdAsync(userIdGuid);
                if (user == null)
                    return ApiResponseDto<UserDto>.ErrorResponse("User not found");

                var userDto = _mapper.Map<UserDto>(user);
                return ApiResponseDto<UserDto>.SuccessResponse(userDto, "User retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user by id {UserId}", userId.Id);
                return ApiResponseDto<UserDto>.ErrorResponse("Failed to retrieve user");
            }
        }

        public async Task<ApiResponseDto<List<UserDto>>> GetAllArtistsAsync()
        {
            try
            {
                _logger.LogInformation("Starting to retrieve all artists");
                var artists = await _userRepository.GetAllArtistsAsync();
                _logger.LogInformation("Retrieved {Count} artists from repository", artists.Count);
                
                var artistDtos = _mapper.Map<List<UserDto>>(artists);
                _logger.LogInformation("Successfully mapped {Count} artists to DTOs", artistDtos.Count);
                
                return ApiResponseDto<List<UserDto>>.SuccessResponse(artistDtos, "Artists retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all artists: {Message}", ex.Message);
                return ApiResponseDto<List<UserDto>>.ErrorResponse($"Failed to retrieve artists: {ex.Message}");
            }
        }
    }
}