using ArtMart.Domain.Enums;

namespace ArtMart.Application.DTOs
{
    public class EmailDto
    {
        public string To { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public bool IsHtml { get; set; } = true;
        public List<EmailAttachmentDto>? Attachments { get; set; }
    }

    public class EmailAttachmentDto
    {
        public string FileName { get; set; } = null!;
        public byte[] Content { get; set; } = null!;
        public string ContentType { get; set; } = "application/pdf";
    }

    public class WelcomeEmailDto
    {
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string? GalleryName { get; set; }
    }

    public class InvoiceEmailDto
    {
        public string BuyerEmail { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string? InvoicePdf { get; set; }
    }

    public class AuctionEndEmailDto
    {
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal WinningBid { get; set; }
        public bool IsWinner { get; set; }
        public DateTime AuctionEndTime { get; set; }
    }

    public class PaymentRequestEmailDto
    {
        public string BuyerEmail { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public string ArtworkTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Guid ArtworkId { get; set; }
    }

    public class BidNotificationEmailDto
    {
        public string ArtistEmail { get; set; } = null!;
        public string ArtistName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public string BidderName { get; set; } = null!;
        public decimal NewBidAmount { get; set; }
        public int TotalBids { get; set; }
        public DateTime BidTime { get; set; }
    }

    public class PaymentConfirmationEmailDto
    {
        public string BuyerEmail { get; set; } = null!;
        public string BuyerName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = null!;
        public string TransactionId { get; set; } = null!;
        public DateTime PaymentDate { get; set; }
    }

    public class RegistrationCredentialsEmailDto
    {
        public string Email { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; }
        public string? GalleryName { get; set; }
    }

    public class AuctionWinnerEmailDto
    {
        public string BidderEmail { get; set; } = null!;
        public string BidderName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public string ArtistName { get; set; } = null!;
        public decimal WinningBid { get; set; }
        public DateTime AuctionEndTime { get; set; }
        public Guid ArtworkId { get; set; }
        public string? ArtworkImageUrl { get; set; }
        public int TotalBids { get; set; }
    }

    public class ArtistSaleNotificationEmailDto
    {
        public string ArtistEmail { get; set; } = null!;
        public string ArtistName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public string WinnerName { get; set; } = null!;
        public decimal FinalPrice { get; set; }
        public DateTime AuctionEndTime { get; set; }
        public Guid ArtworkId { get; set; }
        public string? ArtworkImageUrl { get; set; }
        public int TotalBids { get; set; }
        public decimal CommissionRate { get; set; } = 0.10m; // 10% default
        public decimal ArtistEarnings => FinalPrice * (1 - CommissionRate);
    }

    public class TransactionInitiatedEmailDto
    {
        public string BuyerEmail { get; set; } = null!;
        public string BuyerName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public string InvoiceNumber { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime PaymentDeadline { get; set; }
        public string? InvoicePdf { get; set; }
    }

    public class PaymentCompletedBuyerEmailDto
    {
        public string BuyerEmail { get; set; } = null!;
        public string BuyerName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public string TransactionReference { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? ReceiptPdf { get; set; }
        public string? ArtworkImage { get; set; }
    }

    public class PaymentCompletedArtistEmailDto
    {
        public string ArtistEmail { get; set; } = null!;
        public string ArtistName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public string BuyerName { get; set; } = null!;
        public decimal Amount { get; set; }
        public decimal ArtistEarnings { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TransactionReference { get; set; } = null!;
        public string? PaymentReceiptPdf { get; set; }
    }

    public class OutbidNotificationEmailDto
    {
        public string BidderEmail { get; set; } = null!;
        public string BidderName { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public decimal YourBid { get; set; }
        public decimal NewHighestBid { get; set; }
        public string NewBidderName { get; set; } = null!;
        public DateTime BidTime { get; set; }
        public Guid ArtworkId { get; set; }
    }
}