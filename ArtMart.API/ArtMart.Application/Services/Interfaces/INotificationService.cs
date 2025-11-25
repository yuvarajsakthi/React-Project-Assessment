using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface INotificationService
    {
        Task<ApiResponseDto<BoolDto>> CreateNotificationAsync(IdDto userId, StringDto content);
        Task<ApiResponseDto<BoolDto>> DeleteNotificationAsync(IdDto notificationId, IdDto userId);
    }
}