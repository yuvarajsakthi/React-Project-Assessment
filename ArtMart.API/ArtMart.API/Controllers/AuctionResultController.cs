using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route("api/auction-results")]
    public class AuctionResultController : ControllerBase
    {
        private readonly IBidService _bidService;

        public AuctionResultController(IBidService bidService)
        {
            _bidService = bidService;
        }

        [HttpGet("my-wins")]
        [Authorize(Roles = "Bidder")]
        public async Task<ActionResult<ApiResponseDto<List<BidDto>>>> GetMyWins()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest("User ID not found in token");
            
            var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _bidService.GetWinningBidsAsync(userId);
            return Ok(result);
        }

        [HttpGet("winner/{auctionId}")]
        [Authorize(Roles = "Artist")]
        public async Task<ActionResult<ApiResponseDto<BidDto>>> GetAuctionWinner(Guid auctionId)
        {
            var result = await _bidService.GetHighestBidAsync(new IdDto { Id = auctionId });
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
