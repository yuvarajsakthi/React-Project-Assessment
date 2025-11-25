using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using System.Security.Claims;
using ArtMart.Domain.Enums;
using AutoMapper;

namespace ArtMart.API.Controllers
{
    [Route(ApiConstants.Routes.ApiController)]
    [Authorize]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IValidator<UpdateArtistProfileDto> _artistValidator;
        private readonly IValidator<UpdateBidderProfileDto> _bidderValidator;
        private readonly IMapper _mapper;

        public UserController(
            IUserService userService,
            IValidator<UpdateArtistProfileDto> artistValidator,
            IValidator<UpdateBidderProfileDto> bidderValidator,
            IMapper mapper)
        {
            _userService = userService;
            _artistValidator = artistValidator;
            _bidderValidator = bidderValidator;
            _mapper = mapper;
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> GetProfile()
        {
            var userId = GetCurrentUserId();
            var userIdDto = _mapper.Map<IdDto>(userId);
            var result = await _userService.GetUserByIdAsync(userIdDto);
            return Ok(result);
        }

        [HttpPut("artist/profile")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> UpdateArtistProfile([FromForm] UpdateArtistProfileDto dto)
        {
            var validationResult = await _artistValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseDto<UserDto>.ErrorResponse("Validation failed", errors));
            }

            var userId = GetCurrentUserId();
            var userIdDto = _mapper.Map<IdDto>(userId);
            var result = await _userService.UpdateArtistProfileAsync(userIdDto, dto);
            return Ok(result);
        }

        [HttpPut("bidder/profile")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> UpdateBidderProfile([FromForm] UpdateBidderProfileDto dto)
        {
            var validationResult = await _bidderValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseDto<UserDto>.ErrorResponse("Validation failed", errors));
            }

            var userId = GetCurrentUserId();
            var userIdDto = _mapper.Map<IdDto>(userId);
            var result = await _userService.UpdateBidderProfileAsync(userIdDto, dto);
            return Ok(result);
        }

        private new Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedAccessException("User ID not found in token");
            return userId;
        }
    }
}