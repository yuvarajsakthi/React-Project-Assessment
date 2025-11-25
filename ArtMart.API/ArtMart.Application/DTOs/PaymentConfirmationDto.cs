namespace ArtMart.Application.DTOs
{
    public class PaymentConfirmationDto
    {
        public Guid TransactionId { get; set; }
        public string UpiId { get; set; } = null!;
        public string OtpCode { get; set; } = null!;
    }
}