namespace ArtMart.Application.DTOs
{
    public class BidDto
    {
        public Guid BidId { get; set; }
        public decimal BidAmount { get; set; }
        public DateTime BidTime { get; set; }
        public bool IsWinningBid { get; set; }
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = null!;
        public Guid BidderId { get; set; }
        public string BidderName { get; set; } = null!;
        public DateTime? AuctionEndTime { get; set; }
        public bool IsPaymentCompleted { get; set; }
    }

    public class CreateBidDto
    {
        public Guid ArtworkId { get; set; }
        public decimal BidAmount { get; set; }
    }

    public class BidNotificationDto
    {
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = null!;
        public decimal NewBidAmount { get; set; }
        public string BidderName { get; set; } = null!;
        public DateTime BidTime { get; set; }
        public int TotalBids { get; set; }
    }

    public class ValidateBidRequestDto
    {
        public Guid ArtworkId { get; set; }
        public decimal BidAmount { get; set; }
    }
}