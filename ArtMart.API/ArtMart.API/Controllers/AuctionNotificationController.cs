using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route("api/auction-notifications")]
    [Authorize]
    public class AuctionNotificationController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IUserService _userService;
        private readonly IArtworkService _artworkService;

        public AuctionNotificationController(
            IEmailService emailService, 
            IUserService userService,
            IArtworkService artworkService)
        {
            _emailService = emailService;
            _userService = userService;
            _artworkService = artworkService;
        }

        [HttpPost("notify-me")]
        public async Task<ActionResult<ApiResponseDto<BoolDto>>> NotifyMe([FromBody] NotifyMeRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!Guid.TryParse(userIdClaim, out var userId))
                    return Unauthorized();

                var userResult = await _userService.GetUserByIdAsync(new IdDto { Id = userId });
                if (!userResult.Success || userResult.Data == null)
                    return BadRequest("User not found");

                var artworkResult = await _artworkService.GetArtworkByIdAsync(new IdDto { Id = Guid.Parse(request.ArtworkId) });
                if (!artworkResult.Success || artworkResult.Data == null)
                    return BadRequest("Artwork not found");

                await _emailService.SendAuctionSubscriptionConfirmationAsync(
                    userResult.Data.Email,
                    userResult.Data.FullName,
                    artworkResult.Data.Title,
                    artworkResult.Data.AuctionStartTime
                );

                return Ok(ApiResponseDto<BoolDto>.SuccessResponse(
                    new BoolDto { Value = true },
                    "Notification subscription successful"
                ));
            }
            catch (Exception)
            {
                return BadRequest(ApiResponseDto<BoolDto>.ErrorResponse("Failed to subscribe to notifications"));
            }
        }
    }

    public class NotifyMeRequest
    {
        public string ArtworkId { get; set; } = null!;
    }
}