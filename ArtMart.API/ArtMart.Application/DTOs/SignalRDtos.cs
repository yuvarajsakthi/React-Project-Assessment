namespace ArtMart.Application.DTOs
{
    public class AuctionUpdateDto
    {
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal? CurrentBid { get; set; }
        public int BidCount { get; set; }
        public DateTime? LastBidTime { get; set; }
        public string? LastBidderName { get; set; }
        public bool IsActive { get; set; }
        public TimeSpan? TimeRemaining { get; set; }
        public decimal? PreviousBid { get; set; }
        public string? PreviousBidderName { get; set; }
    }

    public class AuctionEndedDto
    {
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal? WinningBid { get; set; }
        public string? WinnerName { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class UserNotificationDto
    {
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public object? Data { get; set; }
    }

    public class OutbidNotificationDto
    {
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal YourBid { get; set; }
        public decimal NewHighestBid { get; set; }
        public string NewBidderName { get; set; } = string.Empty;
        public DateTime BidTime { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class AuctionWinnerDto
    {
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal WinningBid { get; set; }
        public Guid WinnerId { get; set; }
        public string WinnerName { get; set; } = string.Empty;
        public DateTime AuctionEndTime { get; set; }
        public Guid TransactionId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime PaymentDeadline { get; set; }
    }

    public class TransactionInitiatedDto
    {
        public Guid TransactionId { get; set; }
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime PaymentDeadline { get; set; }
        public string Status { get; set; } = "Pending";
    }
}