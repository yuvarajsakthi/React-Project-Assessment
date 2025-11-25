using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Configuration;

namespace ArtMart.Application.Services.Implementations
{
    public class PdfService : IPdfService
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public PdfService(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(InvoicePdfDto dto)
        {
            try
            {
                var pdfBytes = PdfGenerator.GenerateInvoicePdf(dto.InvoiceNumber, dto.BuyerName, dto.ArtworkTitle, dto.Amount);
                
                if (pdfBytes == null || pdfBytes.Length == 0)
                    throw new InvalidOperationException("Generated PDF is empty");
                
                // Save invoice to file system
                var invoicesPath = _configuration["FileStorage:InvoicesPath"] ?? "wwwroot/invoices";
                var fileName = $"Invoice_{dto.InvoiceNumber}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf";
                await PdfGenerator.SavePdfAsync(pdfBytes, fileName, invoicesPath);
                
                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to generate invoice PDF: {ex.Message}", ex);
            }
        }



        public async Task<ApiResponseDto<byte[]>> GeneratePaymentReceiptAsync(PaymentReceiptDto dto)
        {
            try
            {
                var pdfBytes = PdfGenerator.GeneratePaymentReceiptPdf(dto);
                
                if (pdfBytes == null || pdfBytes.Length == 0)
                    throw new InvalidOperationException("Generated PDF is empty");
                
                // Save PDF to file system
                var receiptsPath = _configuration["FileStorage:ReceiptsPath"] ?? "wwwroot/receipts";
                var fileName = $"Receipt_{dto.TransactionReference}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf";
                var filePath = await PdfGenerator.SavePdfAsync(pdfBytes, fileName, receiptsPath);
                
                return ApiResponseDto<byte[]>.SuccessResponse(pdfBytes);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<byte[]>.ErrorResponse($"Failed to generate payment receipt: {ex.Message}");
            }
        }

        public async Task<StringDto> SavePdfToFileAsync(byte[] pdfBytes, StringDto fileName)
        {
            var invoicesPath = _configuration["FileStorage:InvoicesPath"] ?? "wwwroot/invoices";
            var fullPath = Path.Combine(invoicesPath, fileName.Value);
            
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            await File.WriteAllBytesAsync(fullPath, pdfBytes);
            
            return _mapper.Map<StringDto>(fullPath);
        }


    }
}