namespace ArtMart.Application.DTOs
{
    public class InvoicePdfDto
    {
        public required string InvoiceNumber { get; set; }
        public required string BuyerName { get; set; }
        public required string ArtworkTitle { get; set; }
        public decimal Amount { get; set; }
    }

    public class ReceiptPdfDto
    {
        public required string ReceiptNumber { get; set; }
        public required string CustomerName { get; set; }
        public required string ArtworkTitle { get; set; }
        public decimal Amount { get; set; }
        public string? ArtistName { get; set; }
        public string? TransactionReference { get; set; }
        public Guid? TransactionId { get; set; }
        public Guid? ArtworkId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? BuyerEmail { get; set; }
        public string? SellerEmail { get; set; }
        public string? ArtworkThumbnail { get; set; }
    }

    public class PaymentReceiptDto
    {
        public Guid TransactionId { get; set; }
        public string TransactionReference { get; set; } = null!;
        public string InvoiceNumber { get; set; } = null!;
        public string ArtworkTitle { get; set; } = null!;
        public Guid ArtworkId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = null!;
        public string BuyerName { get; set; } = null!;
        public string BuyerEmail { get; set; } = null!;
        public string SellerName { get; set; } = null!;
        public string SellerEmail { get; set; } = null!;
        public string? ArtworkImage { get; set; }
    }
}