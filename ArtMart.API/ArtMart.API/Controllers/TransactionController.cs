using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.API.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class SendPaymentOtpRequest
{
    public Guid TransactionId { get; set; }
}

public class InitiateTransactionRequest
{
    public string UpiId { get; set; } = null!;
}

namespace ArtMart.API.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly IOtpService _otpService;

        public TransactionController(ITransactionService transactionService, IOtpService otpService)
        {
            _transactionService = transactionService;
            _otpService = otpService;
        }

        [HttpPost("initiate/{artworkId}")]
        [Authorize(Roles = AppConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<TransactionDto>>> InitiateTransaction(Guid artworkId, [FromBody] InitiateTransactionRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
                var artistId = new IdDto { Id = Guid.Parse(userIdClaim) };
                
                var result = await _transactionService.InitiateTransactionAsync(new IdDto { Id = artworkId }, artistId, request.UpiId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Transaction initiation failed", Error = ex.Message });
            }
        }

        [HttpPost("send-payment-otp")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<BoolDto>>> SendPaymentOtp([FromBody] SendPaymentOtpRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var bidderId = Guid.Parse(userIdClaim);
            
            var result = await _transactionService.SendPaymentOtpAsync(bidderId, request.TransactionId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("confirm")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<BoolDto>>> ConfirmPayment([FromBody] PaymentConfirmationDto dto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
                var bidderId = Guid.Parse(userIdClaim);
                

                var result = await _transactionService.ConfirmPaymentAsync(bidderId, dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Payment confirmation failed", Error = ex.Message });
            }
        }

        [HttpPost("artwork")]
        [Authorize(Roles = $"{AppConstants.Roles.Artist},{AppConstants.Roles.Bidder}")]
        public async Task<ActionResult<ApiResponseDto<TransactionDto>>> GetArtworkTransaction([FromBody] IdDto request)
        {
            var result = await _transactionService.GetArtworkTransactionAsync(request);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("my-sales")]
        [Authorize(Roles = AppConstants.Roles.Artist)]
        public async Task<ActionResult<ApiResponseDto<List<TransactionDto>>>> GetMySales()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _transactionService.GetUserSalesAsync(userId);
            return Ok(result);
        }

        [HttpGet("my-purchases")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult<ApiResponseDto<List<TransactionDto>>>> GetMyPurchases()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
            var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
            var result = await _transactionService.GetUserPurchasesAsync(userId);
            return Ok(result);
        }

        [HttpPost("receipt")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult> DownloadReceipt([FromBody] IdDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
                var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
                
                var result = await _transactionService.DownloadReceiptAsync(request, userId);
                if (!result.Success || result.Data == null)
                    return NotFound(result.Message);
                
                return File(result.Data, "application/pdf", $"Receipt_{request.Id}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Failed to download receipt", Error = ex.Message });
            }
        }

        [HttpPost("invoice")]
        [Authorize(Roles = $"{AppConstants.Roles.Artist},{AppConstants.Roles.Bidder}")]
        public async Task<ActionResult> DownloadInvoice([FromBody] IdDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
                var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
                
                var result = await _transactionService.DownloadInvoiceAsync(request, userId);
                if (!result.Success || result.Data == null)
                    return NotFound(result.Message);
                
                return File(result.Data, "application/pdf", $"Invoice_{request.Id}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Failed to download invoice", Error = ex.Message });
            }
        }

        [HttpPost("download-artwork")]
        [Authorize(Roles = AppConstants.Roles.Bidder)]
        public async Task<ActionResult> DownloadArtworkReceipt([FromBody] IdDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
                var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
                
                var transactionResult = await _transactionService.GetArtworkTransactionAsync(request);
                if (!transactionResult.Success || transactionResult.Data == null)
                    return NotFound("Transaction not found for this artwork");
                
                var result = await _transactionService.DownloadReceiptAsync(new IdDto { Id = transactionResult.Data.TransactionId }, userId);
                if (!result.Success || result.Data == null)
                    return NotFound(result.Message);
                
                return File(result.Data, "application/pdf", $"Receipt_{request.Id}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Failed to download artwork receipt", Error = ex.Message });
            }
        }

        [HttpGet("{transactionId}/artwork")]
        [Authorize(Roles = $"{AppConstants.Roles.Artist},{AppConstants.Roles.Bidder}")]
        public async Task<ActionResult> DownloadTransactionArtwork(Guid transactionId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return BadRequest(AppConstants.ErrorMessages.UserIdNotFound);
                var userId = new IdDto { Id = Guid.Parse(userIdClaim) };
                
                var result = await _transactionService.DownloadReceiptAsync(new IdDto { Id = transactionId }, userId);
                if (!result.Success || result.Data == null)
                    return NotFound(result.Message);
                
                return File(result.Data, "application/pdf", $"Artwork_{transactionId}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Failed to download transaction artwork", Error = ex.Message });
            }
        }
    }
}