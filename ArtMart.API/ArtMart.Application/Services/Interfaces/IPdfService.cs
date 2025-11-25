using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IPdfService
    {
        Task<byte[]> GenerateInvoicePdfAsync(InvoicePdfDto dto);
        Task<ApiResponseDto<byte[]>> GeneratePaymentReceiptAsync(PaymentReceiptDto dto);
        Task<StringDto> SavePdfToFileAsync(byte[] pdfBytes, StringDto fileName);
    }
}