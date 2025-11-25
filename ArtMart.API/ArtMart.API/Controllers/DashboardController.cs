using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet(ApiConstants.Actions.Artist)]
        [Authorize(Roles = AppConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<ArtistDashboardDto>>> GetArtistDashboard()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var artistId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _dashboardService.GetArtistDashboardAsync(artistId);
            return Ok(result);
        }

        [HttpGet(ApiConstants.Actions.Bidder)]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<BidderDashboardDto>>> GetBidderDashboard()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var bidderId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _dashboardService.GetBidderDashboardAsync(bidderId);
            return Ok(result);
        }

        [HttpGet("artist/analytics")]
        [Authorize(Roles = AppConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<ArtistAnalyticsDto>>> GetArtistAnalytics()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var artistId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _dashboardService.GetArtistAnalyticsAsync(artistId);
            return Ok(result);
        }

        [HttpGet("bidder/analytics")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<BidderAnalyticsDto>>> GetBidderAnalytics()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var bidderId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _dashboardService.GetBidderAnalyticsAsync(bidderId);
            return Ok(result);
        }
    }
}