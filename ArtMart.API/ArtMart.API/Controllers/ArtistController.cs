using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;

namespace ArtMart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistController : BaseController
    {
        private readonly IUserService _userService;

        public ArtistController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<UserDto>>>> GetAllArtists()
        {
            var result = await _userService.GetAllArtistsAsync();
            return Ok(result);
        }

        [HttpPost("details")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> GetArtistById([FromBody] IdDto request)
        {
            var result = await _userService.GetUserByIdAsync(request);
            return Ok(result);
        }
    }
}