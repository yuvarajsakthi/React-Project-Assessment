using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Hubs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(INotificationRepository notificationRepository, IMapper mapper, ILogger<NotificationService> logger)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponseDto<BoolDto>> CreateNotificationAsync(IdDto userId, StringDto content)
        {
            try
            {
                var notification = new Notification
                {
                    UserId = _mapper.Map<Guid>(userId),
                    NotificationContent = _mapper.Map<string>(content),
                    CreatedAt = DateTime.UtcNow
                };

                await _notificationRepository.CreateAsync(notification);
                _logger.LogInformation("Notification created for user {UserId}", userId.Id);
                
                return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Notification created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create notification for user {UserId}", userId.Id);
                return ApiResponseDto<BoolDto>.ErrorResponse("Failed to create notification");
            }
        }

        public async Task<ApiResponseDto<BoolDto>> DeleteNotificationAsync(IdDto notificationId, IdDto userId)
        {
            try
            {
                if (!int.TryParse(notificationId.Id.ToString(), out int notificationIdInt))
                    return ApiResponseDto<BoolDto>.ErrorResponse("Invalid notification ID format");
                var userIdGuid = _mapper.Map<Guid>(userId);
                
                var notification = await _notificationRepository.GetByIdAsync(notificationIdInt);
                if (notification == null)
                    return ApiResponseDto<BoolDto>.ErrorResponse("Notification not found");

                if (notification.UserId != userIdGuid)
                    return ApiResponseDto<BoolDto>.ErrorResponse("Unauthorized to delete this notification");

                await _notificationRepository.DeleteAsync(notificationIdInt);
                _logger.LogInformation("Notification {NotificationId} deleted by user {UserId}", notificationIdInt, userIdGuid);
                
                return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Notification deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete notification {NotificationId} for user {UserId}", notificationId.Id, userId.Id);
                return ApiResponseDto<BoolDto>.ErrorResponse("Failed to delete notification");
            }
        }
    }
}