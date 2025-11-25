namespace ArtMart.Application.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateNotificationDto
    {
        public Guid UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    public class BidNotificationRequestDto
    {
        public Guid ArtworkId { get; set; }
        public Guid BidderId { get; set; }
        public decimal BidAmount { get; set; }
    }

    public class UserNotificationRequestDto
    {
        public Guid UserId { get; set; }
        public string Message { get; set; } = null!;
        public string Type { get; set; } = null!;
    }

    public class TestBidNotificationRequest
    {
        public Guid ArtworkId { get; set; }
        public Guid BidderId { get; set; }
        public decimal BidAmount { get; set; }
    }

    public class TestOutbidNotificationRequest
    {
        public Guid OutbidUserId { get; set; }
        public Guid ArtworkId { get; set; }
        public decimal OldBid { get; set; }
        public decimal NewBid { get; set; }
        public string NewBidderName { get; set; } = null!;
    }

    public class TestAuctionWinRequest
    {
        public Guid WinnerId { get; set; }
        public Guid ArtworkId { get; set; }
        public decimal WinningBid { get; set; }
    }

    public class TestPaymentConfirmationRequest
    {
        public Guid UserId { get; set; }
        public Guid ArtworkId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionId { get; set; } = null!;
    }
}