using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AutoMapper;

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route(AppConstants.Routes.ApiBids)]
    public class BidController : ControllerBase
    {
        private readonly IBidService _bidService;
        private readonly IMapper _mapper;

        public BidController(IBidService bidService, IMapper mapper)
        {
            _bidService = bidService;
            _mapper = mapper;
        }

        [HttpPost(AppConstants.Actions.Place)]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<BidDto>>> PlaceBid([FromForm] CreateBidDto dto)
        {
            var userIdClaim = User.FindFirst(AppConstants.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var bidderId = _mapper.Map<IdDto>(Guid.Parse(userIdClaim));
            var result = await _bidService.PlaceBidAsync(dto, bidderId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost(AppConstants.Actions.Artwork)]
        [Authorize(Roles = $"{AppConstants.Roles.Artist},{AppConstants.Roles.Bidder}")]
        public async Task<ActionResult<ApiResponseDto<List<BidDto>>>> GetArtworkBids([FromBody] IdDto request)
        {
            var result = await _bidService.GetArtworkBidsAsync(request);
            return Ok(result);
        }

        [HttpGet(AppConstants.Actions.MyBids)]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<List<BidDto>>>> GetMyBids()
        {
            var userIdClaim = User.FindFirst(AppConstants.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var userId = _mapper.Map<IdDto>(Guid.Parse(userIdClaim));
            var result = await _bidService.GetUserBidsAsync(userId);
            return Ok(result);
        }

        [HttpPost(AppConstants.Actions.Highest)]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<BidDto>>> GetHighestBid([FromBody] IdDto request)
        {
            var result = await _bidService.GetHighestBidAsync(request);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{bidId}")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<BoolDto>>> WithdrawBid(Guid bidId)
        {
            var userIdClaim = User.FindFirst(AppConstants.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var bidderId = _mapper.Map<IdDto>(Guid.Parse(userIdClaim));
            var result = await _bidService.WithdrawBidAsync(_mapper.Map<IdDto>(bidId), bidderId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}