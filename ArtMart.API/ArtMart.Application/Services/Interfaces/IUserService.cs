using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponseDto<UserDto>> UpdateArtistProfileAsync(IdDto userId, UpdateArtistProfileDto dto);
        Task<ApiResponseDto<UserDto>> UpdateBidderProfileAsync(IdDto userId, UpdateBidderProfileDto dto);
        Task<ApiResponseDto<UserDto>> GetUserByIdAsync(IdDto userId);
        Task<ApiResponseDto<List<UserDto>>> GetAllArtistsAsync();
    }
}