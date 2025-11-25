using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class ArtMartPaymentGateway : IArtMartPaymentGateway
    {
        private readonly ILogger<ArtMartPaymentGateway> _logger;

        public ArtMartPaymentGateway(ILogger<ArtMartPaymentGateway> logger)
        {
            _logger = logger;
        }

        public async Task<ApiResponseDto<PaymentOrderDto>> CreatePaymentOrderAsync(CreatePaymentOrderDto dto)
        {
            await Task.Delay(500); // Simulate API call delay

            var orderId = $"ORDER_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
            var paymentUrl = $"https://artmart-pay.com/checkout/{orderId}";

            var order = new PaymentOrderDto
            {
                OrderId = orderId,
                Amount = dto.Amount,
                Currency = dto.Currency,
                Status = "CREATED",
                CreatedAt = DateTime.UtcNow,
                PaymentUrl = paymentUrl
            };

            _logger.LogInformation("💳 Payment order created: {OrderId} for amount ₹{Amount}", orderId, dto.Amount);

            return ApiResponseDto<PaymentOrderDto>.SuccessResponse(order, "Payment order created successfully");
        }
    }
}