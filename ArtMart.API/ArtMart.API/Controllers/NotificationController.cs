using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;

public class NotificationDeleteRequest
{
    public int Id { get; set; }
}

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public NotificationController(INotificationRepository notificationRepository, INotificationService notificationService, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserNotifications()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId);
            var notificationDtos = _mapper.Map<List<NotificationDto>>(notifications);

            return Ok(ApiResponseDto<List<NotificationDto>>.SuccessResponse(notificationDtos, "Notifications retrieved successfully"));
        }

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteNotification([FromBody] NotificationDeleteRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var success = await _notificationRepository.DeleteAsync(request.Id);
            return Ok(ApiResponseDto<BoolDto>.SuccessResponse(
                new BoolDto { Value = success },
                success ? "Notification deleted successfully" : "Notification not found"
            ));
        }
    }
}