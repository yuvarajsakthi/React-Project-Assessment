namespace ArtMart.Application.DTOs
{
    public class CreatePaymentOrderDto
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Description { get; set; } = null!;
        public Guid TransactionId { get; set; }
        public string BuyerEmail { get; set; } = null!;
        public string BuyerPhone { get; set; } = null!;
    }

    public class PaymentOrderDto
    {
        public string OrderId { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string PaymentUrl { get; set; } = null!;
    }

    public class ProcessPaymentDto
    {
        public string OrderId { get; set; } = null!;
        public string PaymentMethod { get; set; } = null!;
        public string UpiId { get; set; } = null!;
        public string Pin { get; set; } = null!;
    }

    public class PaymentResultDto
    {
        public string PaymentId { get; set; } = null!;
        public string OrderId { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime ProcessedAt { get; set; }
        public string? FailureReason { get; set; }
    }

    public class PaymentStatusDto
    {
        public string OrderId { get; set; } = null!;
        public string PaymentId { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string? FailureReason { get; set; }
    }
}