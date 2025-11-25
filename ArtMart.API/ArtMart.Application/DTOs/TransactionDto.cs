using ArtMart.Domain.Enums;
using ArtMart.Application.Helpers;

namespace ArtMart.Application.DTOs
{
    public class TransactionDto
    {
        public Guid TransactionId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionDateFormatted => IndianFormatHelper.FormatDateTime(IndianFormatHelper.ConvertToIst(TransactionDate));
        public TransactionStatus Status { get; set; }
        public string? PaymentMethod { get; set; }
        public string? TransactionReference { get; set; }
        public string? PaymentOrderId { get; set; }
        public string? UpiId { get; set; }
        public string? PaymentNote { get; set; }
        public string InvoiceNumber { get; set; } = null!;
        public Guid ArtworkId { get; set; }
        public string ArtworkTitle { get; set; } = null!;
        public Guid BuyerId { get; set; }
        public string BuyerName { get; set; } = null!;
        public Guid SellerId { get; set; }
        public string SellerName { get; set; } = null!;
        public byte[]? InvoicePdf { get; set; }
        public string? InvoicePdfBase64 => InvoicePdf != null ? Convert.ToBase64String(InvoicePdf) : null;
        public DateTime? PaymentDeadline { get; set; }
        public string? PaymentDeadlineFormatted => PaymentDeadline.HasValue ? IndianFormatHelper.FormatDateTime(IndianFormatHelper.ConvertToIst(PaymentDeadline.Value)) : null;
        public bool IsPaymentConfirmed { get; set; }
        public bool IsPaymentOverdue => PaymentDeadline.HasValue && DateTime.UtcNow > PaymentDeadline && Status == TransactionStatus.Pending;
    }

    public class CreateTransactionDto
    {
        public Guid ArtworkId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = Domain.Enums.PaymentMethod.UPI;
        public DateTime? PaymentDeadline { get; set; }
    }

    public class PaymentDto
    {
        public string OrderId { get; set; } = null!;
        public string TransactionId { get; set; } = null!;
        public string PaymentMethod { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = null!;
        public string UpiId { get; set; } = null!;
        public string? PaymentNote { get; set; }
    }

    public class CreateTransactionRequestDto
    {
        public required CreateTransactionDto Transaction { get; set; }
        public Guid SellerId { get; set; }
    }
}