using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<ApiResponseDto<ArtistDashboardDto>> GetArtistDashboardAsync(IdDto artistId);
        Task<ApiResponseDto<BidderDashboardDto>> GetBidderDashboardAsync(IdDto bidderId);
        Task<ApiResponseDto<ArtistAnalyticsDto>> GetArtistAnalyticsAsync(IdDto artistId);
        Task<ApiResponseDto<BidderAnalyticsDto>> GetBidderAnalyticsAsync(IdDto bidderId);

    }
}