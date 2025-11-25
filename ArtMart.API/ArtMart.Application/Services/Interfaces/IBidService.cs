using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IBidService
    {
        Task<ApiResponseDto<BidDto>> PlaceBidAsync(CreateBidDto dto, IdDto bidderId);
        Task<ApiResponseDto<List<BidDto>>> GetArtworkBidsAsync(IdDto artworkId);
        Task<ApiResponseDto<List<BidDto>>> GetUserBidsAsync(IdDto userId);
        Task<ApiResponseDto<BidDto>> GetHighestBidAsync(IdDto artworkId);
        Task<ApiResponseDto<BoolDto>> ValidateBidAsync(IdDto artworkId, DecimalDto bidAmount);
        Task<ApiResponseDto<AuctionUpdateDto>> GetAuctionStateAsync(IdDto artworkId);
        Task<ApiResponseDto<BoolDto>> WithdrawBidAsync(IdDto bidId, IdDto userId);
        Task<ApiResponseDto<List<BidDto>>> GetWinningBidsAsync(IdDto userId);
    }
}