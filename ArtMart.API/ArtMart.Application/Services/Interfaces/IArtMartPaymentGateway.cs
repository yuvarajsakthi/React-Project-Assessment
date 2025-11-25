using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IArtMartPaymentGateway
    {
        Task<ApiResponseDto<PaymentOrderDto>> CreatePaymentOrderAsync(CreatePaymentOrderDto dto);
    }
}