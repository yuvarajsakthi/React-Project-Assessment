using ArtMart.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IArtworkService
    {
        Task<ApiResponseDto<ArtworkDto>> CreateArtworkAsync(CreateArtworkDto dto, IdDto artistId, List<IFormFile> images);
        Task<ApiResponseDto<ArtworkDto>> UpdateArtworkAsync(IdDto artworkId, UpdateArtworkDto dto, IdDto artistId, List<IFormFile>? images = null);
        Task<ApiResponseDto<BoolDto>> DeleteArtworkAsync(IdDto artworkId, IdDto artistId);
        Task<ApiResponseDto<ArtworkDetailsDto>> GetArtworkByIdAsync(IdDto artworkId);
        Task<ApiResponseDto<List<ArtworkDto>>> GetActiveArtworksAsync();
        Task<ApiResponseDto<List<ArtworkDto>>> GetUpcomingArtworksAsync();
        Task<ApiResponseDto<List<ArtworkDto>>> GetCompletedArtworksAsync();
        Task<ApiResponseDto<List<ArtworkDto>>> GetArtistArtworksAsync(IdDto artistId);
        Task<ApiResponseDto<BoolDto>> EndAuctionAsync(IdDto artworkId, IdDto? artistId = null);
        Task<ApiResponseDto<List<ArtworkImageDto>>> GetArtworkImagesAsync(IdDto artworkId);
        Task<ApiResponseDto<BoolDto>> MarkWinnerNotifiedAsync(IdDto artworkId);
    }
}