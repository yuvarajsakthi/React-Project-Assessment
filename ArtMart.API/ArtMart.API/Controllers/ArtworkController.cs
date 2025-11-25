using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using ArtMart.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AppConstants = ArtMart.Application.Constants.AppConstants;

namespace ArtMart.API.Controllers
{
    [Route(ApiConstants.Routes.ApiArtworks)]
    public class ArtworkController : BaseController
    {
        private readonly IArtworkService _artworkService;
        private readonly IMapper _mapper;

        public ArtworkController(IArtworkService artworkService, IMapper mapper)
        {
            _artworkService = artworkService ?? throw new ArgumentNullException(nameof(artworkService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpPost(ApiConstants.Actions.Upload)]
        [Authorize(Roles = ApiConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<ArtworkDto>>> UploadArtwork(
            [FromForm] CreateArtworkDto dto, 
            List<IFormFile> images)
        {
            try
            {
                var artistId = _mapper.Map<IdDto>(GetCurrentUserId());
                var result = await _artworkService.CreateArtworkAsync(dto, artistId, images);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateErrorResponse(ex.Message);
            }
        }

        [HttpGet(ApiConstants.Actions.Mine)]
        [Authorize(Roles = ApiConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkDto>>>> GetMyArtworks()
        {
            try
            {
                var artistId = _mapper.Map<IdDto>(GetCurrentUserId());
                var result = await _artworkService.GetArtistArtworksAsync(artistId);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateErrorResponse(ex.Message);
            }
        }

        [HttpGet(ApiConstants.Actions.Active)]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkDto>>>> GetActiveArtworks()
        {
            var result = await _artworkService.GetActiveArtworksAsync();
            return Ok(result);
        }

        [HttpGet(ApiConstants.Actions.Upcoming)]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkDto>>>> GetUpcomingArtworks()
        {
            var result = await _artworkService.GetUpcomingArtworksAsync();
            return Ok(result);
        }

        [HttpGet(ApiConstants.Actions.Completed)]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkDto>>>> GetCompletedArtworks()
        {
            var result = await _artworkService.GetCompletedArtworksAsync();
            return Ok(result);
        }

        [HttpPost("details")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<ArtworkDetailsDto>>> GetArtworkDetails([FromBody] IdDto request)
        {
            var result = await _artworkService.GetArtworkByIdAsync(request);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = ApiConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<ArtworkDto>>> UpdateArtwork(
            Guid id, 
            [FromForm] UpdateArtworkDto dto, 
            List<IFormFile>? images = null)
        {
            try
            {
                var artistId = _mapper.Map<IdDto>(GetCurrentUserId());
                var artworkId = _mapper.Map<IdDto>(id);
                var result = await _artworkService.UpdateArtworkAsync(artworkId, dto, artistId, images);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateErrorResponse(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = ApiConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<BoolDto>>> DeleteArtwork(Guid id)
        {
            try
            {
                var artistId = _mapper.Map<IdDto>(GetCurrentUserId());
                var result = await _artworkService.DeleteArtworkAsync(_mapper.Map<IdDto>(id), artistId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateErrorResponse(ex.Message);
            }
        }

        [HttpPatch("{id:guid}/" + ApiConstants.Actions.End)]
        [Authorize(Roles = ApiConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<BoolDto>>> EndAuctionEarly(Guid id)
        {
            try
            {
                var artistId = _mapper.Map<IdDto>(GetCurrentUserId());
                var result = await _artworkService.EndAuctionAsync(_mapper.Map<IdDto>(id), artistId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateErrorResponse(ex.Message);
            }
        }

        [HttpPost(ApiConstants.Actions.Artist)]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkDto>>>> GetArtistArtworks([FromBody] IdDto request)
        {
            var result = await _artworkService.GetArtistArtworksAsync(request);
            return Ok(result);
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public ActionResult<ApiResponseDto<List<string>>> GetArtworkCategories()
        {
            var categories = Enum.GetNames(typeof(ArtworkCategory)).ToList();
            var result = new ApiResponseDto<List<string>>
            {
                Success = true,
                Data = categories,
                Message = "Categories retrieved successfully"
            };
            return Ok(result);
        }

        [HttpPost("images")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkImageDto>>>> GetArtworkImages([FromBody] IdDto request)
        {
            var result = await _artworkService.GetArtworkImagesAsync(request);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponseDto<List<ArtworkDto>>>> GetAllArtworks()
        {
            var activeResult = await _artworkService.GetActiveArtworksAsync();
            var upcomingResult = await _artworkService.GetUpcomingArtworksAsync();
            var completedResult = await _artworkService.GetCompletedArtworksAsync();
            
            var allArtworks = new List<ArtworkDto>();
            if (activeResult.Success && activeResult.Data != null)
                allArtworks.AddRange(activeResult.Data);
            if (upcomingResult.Success && upcomingResult.Data != null)
                allArtworks.AddRange(upcomingResult.Data);
            if (completedResult.Success && completedResult.Data != null)
                allArtworks.AddRange(completedResult.Data);
            
            return Ok(new ApiResponseDto<List<ArtworkDto>>
            {
                Success = true,
                Data = allArtworks,
                Message = "All artworks retrieved successfully"
            });
        }

    }
}