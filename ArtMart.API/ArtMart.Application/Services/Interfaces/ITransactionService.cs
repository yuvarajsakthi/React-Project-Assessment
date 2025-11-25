using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<ApiResponseDto<TransactionDto>> CreateTransactionAsync(CreateTransactionDto dto, IdDto buyerId, IdDto sellerId);
        Task<ApiResponseDto<TransactionDto>> ProcessPaymentAsync(PaymentDto paymentDto);
        Task<ApiResponseDto<TransactionDto>> GetTransactionByInvoiceAsync(StringDto invoiceNumber);
        Task<ApiResponseDto<List<TransactionDto>>> GetUserTransactionsAsync(IdDto userId);
        Task<ApiResponseDto<StringDto>> GenerateInvoiceNumberAsync();
        Task<ApiResponseDto<byte[]>> DownloadInvoiceAsync(IdDto transactionId, IdDto userId);
        Task<ApiResponseDto<byte[]>> DownloadReceiptAsync(IdDto transactionId, IdDto userId);
        Task<ApiResponseDto<TransactionDto>> GetArtworkTransactionAsync(IdDto artworkId);
        Task<ApiResponseDto<List<TransactionDto>>> GetUserSalesAsync(IdDto userId);
        Task<ApiResponseDto<List<TransactionDto>>> GetUserPurchasesAsync(IdDto userId);
        Task<ApiResponseDto<BoolDto>> SendInvoiceAsync(IdDto transactionId);
        Task<ApiResponseDto<BoolDto>> ProcessCompletedPaymentAsync(Guid transactionId);
        Task<ApiResponseDto<byte[]>> GenerateReceiptPdfAsync(Guid transactionId);
        Task<ApiResponseDto<TransactionDto>> InitiateTransactionAsync(IdDto artworkId, IdDto artistId, string upiId);
        Task<ApiResponseDto<BoolDto>> SendPaymentOtpAsync(Guid bidderId, Guid transactionId);
        Task<ApiResponseDto<BoolDto>> ConfirmPaymentAsync(Guid bidderId, PaymentConfirmationDto dto);
    }
}