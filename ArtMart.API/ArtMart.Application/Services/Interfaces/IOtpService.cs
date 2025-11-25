using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IOtpService
    {
        Task<BoolDto> SendOtpAsync(SendOtpDto dto);
        Task<BoolDto> VerifyOtpAsync(VerifyOtpDto dto);
    }
}