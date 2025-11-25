using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using Microsoft.AspNetCore.Mvc;
using AppConstants = ArtMart.Application.Constants.AppConstants;

namespace ArtMart.API.Controllers
{
    [Route(ApiConstants.Routes.ApiController)]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly IOtpService _otpService;

        public AuthController(IAuthService authService, IOtpService otpService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _otpService = otpService ?? throw new ArgumentNullException(nameof(otpService));
        }

        [HttpPost(ApiConstants.Actions.Login)]
        public async Task<ActionResult<LoginResponseDto>> Login([FromForm] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { Message = AppConstants.ErrorMessages.InvalidCredentials });
            }
        }

        [HttpPost(ApiConstants.Actions.SendOtp)]
        public async Task<ActionResult<BoolDto>> SendOtp([FromForm] SendOtpDto dto)
        {
            var result = await _otpService.SendOtpAsync(dto);
            return Ok(result);
        }

        [HttpPost($"{ApiConstants.Actions.Register}/{ApiConstants.Actions.Artist}/otp")]
        public async Task<ActionResult<RegistrationResponseDto>> RegisterArtistWithOtp([FromForm] ArtistRegistrationDto dto)
        {
            var result = await _authService.RegisterArtistWithOtpAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost($"{ApiConstants.Actions.Register}/{ApiConstants.Actions.Bidder}/otp")]
        public async Task<ActionResult<RegistrationResponseDto>> RegisterBidderWithOtp([FromForm] BidderRegistrationDto dto)
        {
            var result = await _authService.RegisterBidderWithOtpAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost($"{ApiConstants.Actions.Login}/otp")]
        public async Task<ActionResult<LoginResponseDto>> LoginWithOtp([FromForm] LoginWithOtpDto dto)
        {
            try
            {
                var result = await _authService.LoginWithOtpAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { Message = AppConstants.ErrorMessages.InvalidOtp });
            }
        }

        [HttpPost(ApiConstants.Actions.ResetPassword)]
        public async Task<ActionResult<BoolDto>> ResetPassword([FromForm] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            return result.Value ? Ok(result) : CreateErrorResponse(AppConstants.ErrorMessages.InvalidOtp);
        }

        [HttpPost(ApiConstants.Actions.RefreshToken)]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken([FromForm] RefreshTokenDto dto)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }
    }
}