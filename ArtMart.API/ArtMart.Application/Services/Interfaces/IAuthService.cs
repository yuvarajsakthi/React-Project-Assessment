using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<RegistrationResponseDto> RegisterArtistAsync(ArtistRegistrationDto dto);
        Task<RegistrationResponseDto> RegisterBidderAsync(BidderRegistrationDto dto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<StringDto> GenerateJwtTokenAsync(UserDto user);
        Task<RegistrationResponseDto> RegisterArtistWithOtpAsync(ArtistRegistrationDto dto);
        Task<RegistrationResponseDto> RegisterBidderWithOtpAsync(BidderRegistrationDto dto);
        Task<LoginResponseDto> LoginWithOtpAsync(LoginWithOtpDto dto);
        Task<BoolDto> ResetPasswordAsync(ResetPasswordDto dto);
        Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    }
}