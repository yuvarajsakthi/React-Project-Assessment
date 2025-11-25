using ArtMart.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtMart.Domain.Entities
{
    public class Transaction
    {
        [Key]
        public Guid TransactionId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [Required]
        public TransactionStatus Status { get; set; } = TransactionStatus.NotInitiated;

        public string? PaymentMethod { get; set; }

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        [StringLength(100)]
        public string? PaymentOrderId { get; set; }

        [StringLength(100)]
        public string? UpiId { get; set; }

        public bool IsPaymentConfirmed { get; set; } = false;

        [StringLength(500)]
        public string? PaymentNote { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = null!;

        public byte[]? InvoicePdf { get; set; }

        [StringLength(255)]
        public string? PdfFilePath { get; set; }

        public bool IsInvoiceSent { get; set; } = false;

        public DateTime? InvoiceSentDate { get; set; }

        public DateTime? PaymentDeadline { get; set; }

        public bool IsPaymentOverdue => PaymentDeadline.HasValue && GetIstNow() > PaymentDeadline && Status == TransactionStatus.Pending;
        
        private static DateTime GetIstNow() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

        // Foreign Keys
        [Required]
        public Guid ArtworkId { get; set; }

        [Required]
        public Guid BuyerId { get; set; }

        [Required]
        public Guid SellerId { get; set; }

        // Navigation Properties
        [ForeignKey("ArtworkId")]
        public Artwork Artwork { get; set; } = null!;

        [ForeignKey("BuyerId")]
        public User Buyer { get; set; } = null!;

        [ForeignKey("SellerId")]
        public User Seller { get; set; } = null!;
    }
}
