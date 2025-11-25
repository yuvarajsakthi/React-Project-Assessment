using ArtMart.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PdfController : BaseController
    {
        private readonly IConfiguration _configuration;

        public PdfController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("list")]
        public ActionResult<ApiResponseDto<List<string>>> GetSavedPdfs()
        {
            var invoicesPath = _configuration["FileStorage:InvoicesPath"] ?? "wwwroot/invoices";
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), invoicesPath);
            
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
                return Ok(new ApiResponseDto<List<string>> 
                { 
                    Success = true, 
                    Data = new List<string>(), 
                    Message = "No PDFs found" 
                });
            }

            var pdfFiles = Directory.GetFiles(fullPath, "*.pdf")
                .Select(Path.GetFileName)
                .Where(f => f != null)
                .Cast<string>()
                .OrderByDescending(f => f)
                .ToList();

            return Ok(new ApiResponseDto<List<string>> 
            { 
                Success = true, 
                Data = pdfFiles, 
                Message = $"Found {pdfFiles.Count} PDF files" 
            });
        }

        [HttpGet("download/{fileName}")]
        public IActionResult DownloadPdf(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || !fileName.EndsWith(".pdf"))
            {
                return BadRequest("Invalid file name");
            }

            var invoicesPath = _configuration["FileStorage:InvoicesPath"] ?? "wwwroot/invoices";
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), invoicesPath, fileName);

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound("PDF file not found");
            }

            var fileBytes = System.IO.File.ReadAllBytes(fullPath);
            return File(fileBytes, "application/pdf", fileName);
        }

        [HttpGet("storage-info")]
        public ActionResult<ApiResponseDto<object>> GetStorageInfo()
        {
            var invoicesPath = _configuration["FileStorage:InvoicesPath"] ?? "wwwroot/invoices";
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), invoicesPath);
            
            var info = new
            {
                StoragePath = fullPath,
                PathExists = Directory.Exists(fullPath),
                TotalFiles = Directory.Exists(fullPath) ? Directory.GetFiles(fullPath, "*.pdf").Length : 0,
                TotalSizeKB = Directory.Exists(fullPath) 
                    ? Directory.GetFiles(fullPath, "*.pdf").Sum(f => new FileInfo(f).Length) / 1024 
                    : 0
            };

            return Ok(new ApiResponseDto<object> 
            { 
                Success = true, 
                Data = info, 
                Message = "PDF storage information" 
            });
        }
    }
}