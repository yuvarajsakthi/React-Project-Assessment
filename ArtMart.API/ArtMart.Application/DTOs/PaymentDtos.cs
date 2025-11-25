namespace ArtMart.Application.DTOs
{

    public class PaymentResponseDto
    {
        public string TransactionId { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime ProcessedAt { get; set; }
    }

    public class CreateOrderRequestDto
    {
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
    }



}