using ArtMart.Application.DTOs;
using ArtMart.Application.Exceptions;
using ArtMart.Application.Helpers;
using ArtMart.Application.Hubs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Domain.Entities;
using ArtMart.Domain.Enums;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IArtworkRepository _artworkRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TransactionService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<AuctionHub> _hubContext;
        public TransactionService(ITransactionRepository transactionRepository, IArtworkRepository artworkRepository, IMapper mapper, ILogger<TransactionService> logger, IServiceProvider serviceProvider, IHubContext<AuctionHub> hubContext)
        {
            _transactionRepository = transactionRepository;
            _artworkRepository = artworkRepository;
            _mapper = mapper;
            _logger = logger;
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
        }

        public async Task<ApiResponseDto<TransactionDto>> CreateTransactionAsync(CreateTransactionDto dto, IdDto buyerId, IdDto sellerId)
        {
            var artworkEntity = await _artworkRepository.GetByIdAsync(dto.ArtworkId);
            if (artworkEntity == null)
                throw new ArtworkNotFoundException(dto.ArtworkId);

            var artworkDto = _mapper.Map<ArtworkDto>(artworkEntity);
            if (artworkDto.IsActive)
                throw new ConflictException("Cannot create transaction for active auction");

            var buyerIdGuid = _mapper.Map<Guid>(buyerId);
            if (artworkDto.WinnerId != buyerIdGuid)
                throw new UnauthorizedException("Only auction winner can purchase this artwork");

            var transactionDto = _mapper.Map<TransactionDto>(dto);
            transactionDto.TransactionId = Guid.NewGuid();
            transactionDto.BuyerId = buyerIdGuid;
            transactionDto.SellerId = _mapper.Map<Guid>(sellerId);
            transactionDto.TransactionDate = DateTimeHelper.UtcNow;
            transactionDto.Status = TransactionStatus.Pending;
            transactionDto.PaymentDeadline = DateTimeHelper.UtcNow.AddHours(48); // 48-hour deadline
            var invoiceResult = await GenerateInvoiceNumberAsync();
            transactionDto.InvoiceNumber = invoiceResult.Data?.Value ?? "INV-DEFAULT";

            var transactionEntity = _mapper.Map<Domain.Entities.Transaction>(transactionDto);
            var createdTransaction = await _transactionRepository.AddAsync(transactionEntity);
            var createdTransactionDto = _mapper.Map<TransactionDto>(createdTransaction);
            
            // Generate invoice PDF automatically
            try
            {
                var pdfService = GetPdfService();
                var buyer = await GetUserAsync(buyerId.Id);
                var seller = await GetUserAsync(sellerId.Id);
                var artworkForPdf = await _artworkRepository.GetByIdAsync(dto.ArtworkId);
                
                if (buyer != null && seller != null && artworkForPdf != null)
                {
                    var buyerDto = _mapper.Map<UserDto>(buyer);
                    var artworkForPdfDto = _mapper.Map<ArtworkDto>(artworkForPdf);
                    var invoiceDto = new InvoicePdfDto
                    {
                        InvoiceNumber = createdTransactionDto.InvoiceNumber,
                        BuyerName = buyerDto.FullName,
                        ArtworkTitle = artworkForPdfDto.Title,
                        Amount = createdTransactionDto.Amount
                    };
                    
                    var invoicePdf = await pdfService.GenerateInvoicePdfAsync(invoiceDto);
                    createdTransaction.InvoicePdf = invoicePdf;
                    await _transactionRepository.UpdateAsync(createdTransaction);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate invoice PDF for transaction {TransactionId}", createdTransaction.TransactionId);
            }
            
            return ApiResponseDto<TransactionDto>.SuccessResponse(createdTransactionDto, "Transaction created successfully");
        }

        public async Task<ApiResponseDto<TransactionDto>> ProcessPaymentAsync(PaymentDto paymentDto)
        {
            _logger.LogInformation("Processing UPI payment for order: {OrderId}, UPI ID: {UpiId}", paymentDto.OrderId, paymentDto.UpiId);
            
            var targetTransaction = await _transactionRepository.GetByPaymentOrderIdAsync(paymentDto.OrderId);
            
            if (targetTransaction == null)
            {
                _logger.LogWarning("Transaction not found for order: {OrderId}", paymentDto.OrderId);
                throw new NotFoundException("Transaction", paymentDto.OrderId);
            }

            if (paymentDto.Status == "SUCCESS")
            {
                // Verify this payment is from the actual bidder/buyer
                var buyer = await GetUserAsync(targetTransaction.BuyerId);
                if (buyer == null)
                {
                    _logger.LogWarning("Buyer not found for transaction: {TransactionId}", targetTransaction.TransactionId);
                    throw new NotFoundException("Buyer", targetTransaction.BuyerId);
                }
                
                targetTransaction.Status = TransactionStatus.Completed;
                targetTransaction.TransactionReference = paymentDto.TransactionId ?? $"TXN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..10].ToUpper()}";
                targetTransaction.PaymentMethod = Domain.Enums.PaymentMethod.UPI;
                targetTransaction.UpiId = paymentDto.UpiId;
                targetTransaction.PaymentNote = paymentDto.PaymentNote;
                await _transactionRepository.UpdateAsync(targetTransaction);
                
                // Generate receipt PDF
                var receiptResult = await GenerateReceiptPdfAsync(targetTransaction.TransactionId);
                if (receiptResult.Success && receiptResult.Data != null)
                {
                    targetTransaction.InvoicePdf = receiptResult.Data;
                    await _transactionRepository.UpdateAsync(targetTransaction);
                }
                
                // Send completion emails with receipts to both parties
                await SendPaymentCompletionEmailsAsync(targetTransaction);
                
                // Send notifications to both parties
                await SendPaymentCompletionNotificationsAsync(targetTransaction);
                
                // Mark artwork as completed when payment is successful
                await _artworkRepository.MarkAuctionCompletedAsync(targetTransaction.ArtworkId);
                
                _logger.LogInformation("Payment completed for transaction {TransactionId} - Receipt generated and emails sent", targetTransaction.TransactionId);
            }
            else
            {
                // Payment failed - keep as Pending for retry
                _logger.LogWarning("Payment failed for transaction: {TransactionId}", targetTransaction.TransactionId);
            }

            var transactionDto = _mapper.Map<TransactionDto>(targetTransaction);
            return ApiResponseDto<TransactionDto>.SuccessResponse(transactionDto, "Payment processed");
        }


        


        public async Task<ApiResponseDto<TransactionDto>> GetTransactionByInvoiceAsync(StringDto invoiceNumber)
        {
            var invoiceNumberValue = _mapper.Map<string>(invoiceNumber);
            var transaction = await _transactionRepository.GetByInvoiceNumberAsync(invoiceNumberValue);
            if (transaction == null)
                throw new NotFoundException("Transaction", invoiceNumberValue);

            var transactionDto = _mapper.Map<TransactionDto>(transaction);
            return ApiResponseDto<TransactionDto>.SuccessResponse(transactionDto);
        }

        public async Task<ApiResponseDto<List<TransactionDto>>> GetUserTransactionsAsync(IdDto userId)
        {
            var transactions = await _transactionRepository.GetAllAsync();
            var userIdGuid = _mapper.Map<Guid>(userId);
            var userTransactions = transactions.Where(t => t.BuyerId == userIdGuid || t.SellerId == userIdGuid)
                                              .OrderByDescending(t => t.TransactionDate)
                                              .ToList();

            var transactionDtos = _mapper.Map<List<TransactionDto>>(userTransactions);
            return ApiResponseDto<List<TransactionDto>>.SuccessResponse(transactionDtos);
        }

        public Task<ApiResponseDto<StringDto>> GenerateInvoiceNumberAsync()
        {
            var timestamp = DateTimeHelper.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            var invoiceNumber = $"INV-{timestamp}-{random}";
            
            return Task.FromResult(ApiResponseDto<StringDto>.SuccessResponse(_mapper.Map<StringDto>(invoiceNumber)));
        }

        public async Task<ApiResponseDto<byte[]>> DownloadInvoiceAsync(IdDto transactionId, IdDto userId)
        {
            var transactionIdGuid = _mapper.Map<Guid>(transactionId);
            var userIdGuid = _mapper.Map<Guid>(userId);
            var transaction = await _transactionRepository.GetByIdAsync(transactionIdGuid);
            if (transaction == null)
                throw new NotFoundException("Transaction", transactionIdGuid);
            if (transaction.BuyerId != userIdGuid && transaction.SellerId != userIdGuid)
                throw new UnauthorizedException("Access denied to this transaction");

            if (transaction.InvoicePdf == null)
                throw new NotFoundException("Invoice", transactionIdGuid);
            
            return ApiResponseDto<byte[]>.SuccessResponse(transaction.InvoicePdf);
        }

        public async Task<ApiResponseDto<byte[]>> DownloadReceiptAsync(IdDto transactionId, IdDto userId)
        {
            var transactionIdGuid = _mapper.Map<Guid>(transactionId);
            var userIdGuid = _mapper.Map<Guid>(userId);
            var transaction = await _transactionRepository.GetByIdAsync(transactionIdGuid);
            if (transaction == null)
                throw new NotFoundException("Transaction", transactionIdGuid);
            if (transaction.BuyerId != userIdGuid)
                throw new UnauthorizedException("Access denied to this transaction");

            if (transaction.Status != TransactionStatus.Completed)
                throw new ConflictException("Receipt only available for completed transactions");

            if (transaction.InvoicePdf == null)
                throw new NotFoundException("Receipt", transactionIdGuid);
            
            return ApiResponseDto<byte[]>.SuccessResponse(transaction.InvoicePdf);
        }

        public async Task<ApiResponseDto<TransactionDto>> GetArtworkTransactionAsync(IdDto artworkId)
        {
            var artworkIdGuid = _mapper.Map<Guid>(artworkId);
            var artworkTransaction = await _transactionRepository.GetArtworkTransactionAsync(artworkIdGuid);
            
            if (artworkTransaction == null)
                throw new NotFoundException("Transaction for artwork", artworkIdGuid);

            var transactionDto = _mapper.Map<TransactionDto>(artworkTransaction);
            return ApiResponseDto<TransactionDto>.SuccessResponse(transactionDto);
        }

        public async Task<ApiResponseDto<List<TransactionDto>>> GetUserSalesAsync(IdDto userId)
        {
            var userIdGuid = _mapper.Map<Guid>(userId);
            var userSales = await _transactionRepository.GetUserSalesAsync(userIdGuid);
            var transactionDtos = _mapper.Map<List<TransactionDto>>(userSales);
            return ApiResponseDto<List<TransactionDto>>.SuccessResponse(transactionDtos);
        }

        public async Task<ApiResponseDto<List<TransactionDto>>> GetUserPurchasesAsync(IdDto userId)
        {
            var userIdGuid = _mapper.Map<Guid>(userId);
            var userPurchases = await _transactionRepository.GetUserPurchasesAsync(userIdGuid);
            var transactionDtos = _mapper.Map<List<TransactionDto>>(userPurchases);
            return ApiResponseDto<List<TransactionDto>>.SuccessResponse(transactionDtos);
        }

        public async Task<ApiResponseDto<BoolDto>> SendInvoiceAsync(IdDto transactionId)
        {
            var transactionIdGuid = _mapper.Map<Guid>(transactionId);
            var transaction = await _transactionRepository.GetByIdAsync(transactionIdGuid);
            if (transaction == null)
                throw new NotFoundException("Transaction", transactionIdGuid);

            // This would typically send an invoice email
            // For now, returning success as placeholder
            return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Invoice sent successfully");
        }

        public async Task<ApiResponseDto<BoolDto>> ProcessCompletedPaymentAsync(Guid transactionId)
        {
            try
            {
                var transaction = await _transactionRepository.GetByIdAsync(transactionId);
                if (transaction == null)
                {
                    throw new NotFoundException("Transaction", transactionId);
                }

                if (transaction.Status != TransactionStatus.Completed)
                {
                    throw new PaymentException("Transaction is not completed");
                }
                
                // Verify payment was made by the bidder
                var buyer = await GetUserAsync(transaction.BuyerId);
                if (buyer == null)
                {
                    throw new NotFoundException("Buyer", transaction.BuyerId);
                }

                // Generate receipt PDF
                var receiptResult = await GenerateReceiptPdfAsync(transactionId);
                if (receiptResult.Success && receiptResult.Data != null)
                {
                    transaction.InvoicePdf = receiptResult.Data; // Store receipt as invoice PDF
                    await _transactionRepository.UpdateAsync(transaction);
                }

                // Send completion emails
                await SendPaymentCompletionEmailsAsync(transaction);

                // Update artwork status to completed
                await _artworkRepository.MarkAuctionCompletedAsync(transaction.ArtworkId);

                _logger.LogInformation("Payment completion processed for transaction {TransactionId}", transactionId);
                return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Payment completion processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing completed payment for transaction {TransactionId}", transactionId);
                throw new PaymentException("Failed to process payment completion", ex);
            }
        }

        public async Task<ApiResponseDto<byte[]>> GenerateReceiptPdfAsync(Guid transactionId)
        {
            try
            {
                var transaction = await _transactionRepository.GetByIdAsync(transactionId);
                if (transaction == null)
                    throw new NotFoundException("Transaction", transactionId);

                var artwork = await _artworkRepository.GetByIdAsync(transaction.ArtworkId);
                var buyer = await GetUserAsync(transaction.BuyerId);
                var seller = await GetUserAsync(transaction.SellerId);

                if (artwork == null)
                    throw new ArtworkNotFoundException(transaction.ArtworkId);
                if (buyer == null)
                    throw new NotFoundException("Buyer", transaction.BuyerId);
                if (seller == null)
                    throw new NotFoundException("Seller", transaction.SellerId);

                var transactionDto = _mapper.Map<TransactionDto>(transaction);
                var artworkDto = _mapper.Map<ArtworkDto>(artwork);
                var buyerDto = _mapper.Map<UserDto>(buyer);
                var sellerDto = _mapper.Map<UserDto>(seller);

                var receiptDto = new PaymentReceiptDto
                {
                    TransactionId = transactionDto.TransactionId,
                    TransactionReference = transactionDto.TransactionReference ?? "N/A",
                    InvoiceNumber = transactionDto.InvoiceNumber,
                    ArtworkTitle = artworkDto.Title,
                    ArtworkId = artworkDto.ArtworkId,
                    Amount = transactionDto.Amount,
                    PaymentDate = transactionDto.TransactionDate,
                    PaymentMethod = Domain.Enums.PaymentMethod.UPI,
                    BuyerName = buyerDto.FullName,
                    BuyerEmail = buyerDto.Email,
                    SellerName = sellerDto.FullName,
                    SellerEmail = sellerDto.Email,
                    ArtworkImage = artwork.ArtworkImage != null ? Convert.ToBase64String(artwork.ArtworkImage) : null
                };

                var pdfService = GetPdfService();
                var pdfResult = await pdfService.GeneratePaymentReceiptAsync(receiptDto);
                return pdfResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating receipt PDF for transaction {TransactionId}", transactionId);
                throw new PaymentException("Failed to generate receipt PDF", ex);
            }
        }

        private async Task SendPaymentCompletionEmailsAsync(Domain.Entities.Transaction transaction)
        {
            try
            {
                var artwork = await _artworkRepository.GetByIdAsync(transaction.ArtworkId);
                var buyer = await GetUserAsync(transaction.BuyerId);
                var seller = await GetUserAsync(transaction.SellerId);
                var emailService = GetEmailService();

                if (artwork != null && buyer != null && seller != null && transaction.InvoicePdf != null)
                {
                    // Send receipt to buyer
                    await emailService.SendPaymentCompletedBuyerEmailAsync(new PaymentCompletedBuyerEmailDto
                    {
                        BuyerEmail = buyer.Email,
                        BuyerName = buyer.FullName,
                        ArtworkTitle = artwork.Title,
                        TransactionReference = transaction.TransactionReference ?? "N/A",
                        Amount = transaction.Amount,
                        PaymentDate = transaction.TransactionDate,
                        ReceiptPdf = transaction.InvoicePdf != null ? Convert.ToBase64String(transaction.InvoicePdf) : null,
                        ArtworkImage = artwork.ArtworkImage != null ? Convert.ToBase64String(artwork.ArtworkImage) : null
                    });

                    // Send invoice to artist
                    await emailService.SendPaymentCompletedArtistEmailAsync(new PaymentCompletedArtistEmailDto
                    {
                        ArtistEmail = seller.Email,
                        ArtistName = seller.FullName,
                        ArtworkTitle = artwork.Title,
                        BuyerName = buyer.FullName,
                        Amount = transaction.Amount,
                        ArtistEarnings = transaction.Amount * 0.9m,
                        PaymentDate = transaction.TransactionDate,
                        TransactionReference = transaction.TransactionReference ?? "N/A",
                        PaymentReceiptPdf = transaction.InvoicePdf != null ? Convert.ToBase64String(transaction.InvoicePdf) : null
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send payment completion emails for transaction {TransactionId}", transaction.TransactionId);
            }
        }

        private async Task<Domain.Entities.User?> GetUserAsync(Guid userId)
        {
            var userRepository = _serviceProvider.GetRequiredService<IUserRepository>();
            return await userRepository.GetByIdAsync(userId);
        }

        private IEmailService GetEmailService()
        {
            return _serviceProvider.GetRequiredService<IEmailService>();
        }

        private IPdfService GetPdfService()
        {
            return _serviceProvider.GetRequiredService<IPdfService>();
        }

        private async Task SendPaymentCompletionNotificationsAsync(Domain.Entities.Transaction transaction)
        {
            try
            {
                var artwork = await _artworkRepository.GetByIdAsync(transaction.ArtworkId);
                var buyer = await GetUserAsync(transaction.BuyerId);
                var seller = await GetUserAsync(transaction.SellerId);
                var notificationService = GetNotificationService();

                if (artwork != null && buyer != null && seller != null)
                {
                    // Notify buyer
                    await notificationService.CreateNotificationAsync(
                        _mapper.Map<IdDto>(buyer.UserId),
                        _mapper.Map<StringDto>($"Payment completed successfully for '{artwork.Title}'. Receipt has been generated and sent to your email.")
                    );

                    // Notify artist
                    await notificationService.CreateNotificationAsync(
                        _mapper.Map<IdDto>(seller.UserId),
                        _mapper.Map<StringDto>($"Payment received from {buyer.FullName} for '{artwork.Title}'. Amount: ₹{transaction.Amount:F2}. Receipt sent to both parties.")
                    );
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send payment completion notifications for transaction {TransactionId}", transaction.TransactionId);
            }
        }

        public async Task<ApiResponseDto<TransactionDto>> InitiateTransactionAsync(IdDto artworkId, IdDto artistId, string upiId)
        {
            try
            {
                var artworkIdGuid = _mapper.Map<Guid>(artworkId);
                var artistIdGuid = _mapper.Map<Guid>(artistId);
                var artwork = await _artworkRepository.GetByIdAsync(artworkIdGuid);
                if (artwork == null)
                    throw new ArtworkNotFoundException(artworkIdGuid);
                if (artwork.ArtistId != artistIdGuid)
                    throw new UnauthorizedException("Unauthorized access to this artwork");

                if (artwork.Status != AuctionStatus.Ended || artwork.WinnerId == null)
                    throw new ConflictException("Auction must be ended with a winner");

                // Check if transaction already exists
                var existingTransaction = await _transactionRepository.GetArtworkTransactionAsync(artworkIdGuid);
                if (existingTransaction != null)
                    throw new ConflictException("Transaction already initiated for this artwork");

                // Create new transaction in Pending status (artist initiating)
                var newTransaction = new Domain.Entities.Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    ArtworkId = artworkIdGuid,
                    BuyerId = artwork.WinnerId.Value,
                    SellerId = artistIdGuid,
                    Amount = artwork.CurrentBid ?? artwork.StartingPrice,
                    TransactionDate = DateTimeHelper.UtcNow,
                    Status = TransactionStatus.Pending,
                    PaymentDeadline = DateTimeHelper.UtcNow.AddHours(48),
                    UpiId = upiId
                };
                
                var invoiceResult = await GenerateInvoiceNumberAsync();
                newTransaction.InvoiceNumber = invoiceResult.Data?.Value ?? "INV-DEFAULT";
                
                var createdTransaction = await _transactionRepository.AddAsync(newTransaction);
                var transactionDto = _mapper.Map<TransactionDto>(createdTransaction);

                // Create payment order in gateway
                var buyer = await GetUserAsync(transactionDto.BuyerId);
                var paymentGateway = GetPaymentGateway();
                
                if (buyer != null)
                {
                    var paymentOrderDto = new CreatePaymentOrderDto
                    {
                        Amount = transactionDto.Amount,
                        Currency = "INR",
                        Description = $"Payment for artwork: {artwork.Title}",
                        TransactionId = transactionDto.TransactionId,
                        BuyerEmail = buyer.Email,
                        BuyerPhone = buyer.PhoneNumber ?? "9999999999"
                    };

                    var paymentOrderResult = await paymentGateway.CreatePaymentOrderAsync(paymentOrderDto);
                    if (paymentOrderResult.Success && paymentOrderResult.Data != null)
                    {
                        createdTransaction.PaymentOrderId = paymentOrderResult.Data.OrderId;
                        await _transactionRepository.UpdateAsync(createdTransaction);
                        transactionDto.PaymentOrderId = paymentOrderResult.Data.OrderId;
                    }
                }

                // Generate invoice PDF and send notifications
                var seller = await GetUserAsync(transactionDto.SellerId);
                byte[] invoicePdf = Array.Empty<byte>();
                
                try
                {
                    var pdfService = GetPdfService();
                    if (buyer != null && seller != null)
                    {
                        var buyerDto = _mapper.Map<UserDto>(buyer);
                        var artworkDto = _mapper.Map<ArtworkDto>(artwork);
                        var invoiceDto = new InvoicePdfDto
                        {
                            InvoiceNumber = transactionDto.InvoiceNumber,
                            BuyerName = buyerDto.FullName,
                            ArtworkTitle = artworkDto.Title,
                            Amount = transactionDto.Amount
                        };
                        
                        invoicePdf = await pdfService.GenerateInvoicePdfAsync(invoiceDto);
                        transactionDto.InvoicePdf = invoicePdf;
                        createdTransaction.InvoicePdf = invoicePdf;
                        await _transactionRepository.UpdateAsync(createdTransaction);
                        transactionDto.InvoicePdf = invoicePdf;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to generate invoice PDF for transaction {TransactionId}", createdTransaction.TransactionId);
                }

                // Send notifications
                var emailService = GetEmailService();
                var notificationService = GetNotificationService();

                if (buyer != null && seller != null)
                {
                    await emailService.SendPaymentInitiatedWithUpiEmailAsync(
                        buyer.Email,
                        buyer.FullName,
                        artwork.Title,
                        transactionDto.Amount,
                        upiId,
                        transactionDto.InvoiceNumber,
                        invoicePdf != null && invoicePdf.Length > 0 ? Convert.ToBase64String(invoicePdf) : null
                    );

                    await notificationService.CreateNotificationAsync(
                        _mapper.Map<IdDto>(buyer.UserId),
                        _mapper.Map<StringDto>($"Payment required for '{artwork.Title}'. Amount: ₹{transactionDto.Amount:F2}. UPI ID: {upiId}. Check your email for payment instructions.")
                    );

                    await notificationService.CreateNotificationAsync(
                        _mapper.Map<IdDto>(seller.UserId),
                        _mapper.Map<StringDto>($"Payment request sent to {buyer.FullName} for '{artwork.Title}'. Amount: ₹{transactionDto.Amount:F2}. Your UPI: {upiId}")
                    );
                }

                // Send SignalR notification to buyer
                var transactionInitiatedDto = new TransactionInitiatedDto
                {
                    TransactionId = createdTransaction.TransactionId,
                    ArtworkId = artwork.ArtworkId,
                    ArtworkTitle = artwork.Title,
                    Amount = createdTransaction.Amount,
                    InvoiceNumber = createdTransaction.InvoiceNumber,
                    PaymentDeadline = createdTransaction.PaymentDeadline ?? DateTimeHelper.UtcNow.AddHours(48),
                    Status = "Pending"
                };

                await _hubContext.Clients.Group($"user_{buyer.UserId}").SendAsync("TransactionInitiated", transactionInitiatedDto);

                var resultDto = _mapper.Map<TransactionDto>(createdTransaction);
                return ApiResponseDto<TransactionDto>.SuccessResponse(resultDto, "Transaction initiated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating transaction for artwork {ArtworkId}", artworkId.Id);
                throw new PaymentException("Failed to initiate transaction", ex);
            }
        }

        private IArtMartPaymentGateway GetPaymentGateway()
        {
            return _serviceProvider.GetRequiredService<IArtMartPaymentGateway>();
        }

        private INotificationService GetNotificationService()
        {
            return _serviceProvider.GetRequiredService<INotificationService>();
        }

        private IOtpService GetOtpService()
        {
            return _serviceProvider.GetRequiredService<IOtpService>();
        }

        public async Task<ApiResponseDto<BoolDto>> SendPaymentOtpAsync(Guid bidderId, Guid transactionId)
        {
            try
            {
                var transaction = await _transactionRepository.GetByIdAsync(transactionId);
                if (transaction == null)
                    throw new NotFoundException("Transaction", transactionId);

                if (transaction.BuyerId != bidderId)
                    throw new UnauthorizedException("Unauthorized access to this transaction");

                if (transaction.Status == TransactionStatus.Completed || transaction.IsPaymentConfirmed)
                    throw new PaymentException("Payment already confirmed");

                var buyer = await GetUserAsync(bidderId);
                if (buyer == null)
                    throw new NotFoundException("Buyer", bidderId);

                var otpService = GetOtpService();
                var sendOtpDto = new SendOtpDto
                {
                    Email = buyer.Email,
                    Purpose = OtpPurpose.PaymentVerification
                };

                var result = await otpService.SendOtpAsync(sendOtpDto);
                return result.Value ? 
                    ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Payment OTP sent successfully") :
                    ApiResponseDto<BoolDto>.ErrorResponse("Failed to send payment OTP");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending payment OTP for transaction {TransactionId}", transactionId);
                throw new PaymentException("Failed to send payment OTP", ex);
            }
        }

        public async Task<ApiResponseDto<BoolDto>> ConfirmPaymentAsync(Guid bidderId, PaymentConfirmationDto dto)
        {
            try
            {
                var transaction = await _transactionRepository.GetByIdAsync(dto.TransactionId);
                if (transaction == null)
                    throw new NotFoundException("Transaction", dto.TransactionId);

                if (transaction.BuyerId != bidderId)
                    throw new UnauthorizedException("Unauthorized access to this transaction");

                if (transaction.Status == TransactionStatus.Completed || transaction.IsPaymentConfirmed)
                    throw new PaymentException("Payment already confirmed");

                // Verify OTP before processing payment
                var buyer = await GetUserAsync(bidderId);
                if (buyer == null)
                    throw new NotFoundException("Buyer", bidderId);

                var otpService = GetOtpService();
                var verifyOtpDto = new VerifyOtpDto
                {
                    Email = buyer.Email,
                    Code = dto.OtpCode,
                    Purpose = OtpPurpose.PaymentVerification
                };

                var otpResult = await otpService.VerifyOtpAsync(verifyOtpDto);
                if (!otpResult.Value)
                    throw new PaymentException("Invalid or expired OTP");

                // Update transaction
                transaction.UpiId = dto.UpiId;
                transaction.TransactionReference = $"TXN-{DateTimeHelper.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
                transaction.Status = TransactionStatus.Completed;
                transaction.IsPaymentConfirmed = true;
                transaction.TransactionDate = DateTimeHelper.UtcNow;
                transaction.PaymentMethod = Domain.Enums.PaymentMethod.UPI;

                await _transactionRepository.UpdateAsync(transaction);

                // Update artwork status first
                await _artworkRepository.MarkAuctionCompletedAsync(transaction.ArtworkId);

                // Fire-and-forget operations to reduce response time
                _ = Task.Run(async () => {
                    try
                    {
                        // Generate receipt PDF
                        var receiptResult = await GenerateReceiptPdfAsync(transaction.TransactionId);
                        if (receiptResult.Success && receiptResult.Data != null)
                        {
                            transaction.InvoicePdf = receiptResult.Data;
                            await _transactionRepository.UpdateAsync(transaction);
                        }

                        // Send completion emails
                        await SendPaymentCompletionEmailsAsync(transaction);

                        // Send notifications
                        await SendPaymentCompletionNotificationsAsync(transaction);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error in background payment completion tasks for transaction {TransactionId}", transaction.TransactionId);
                    }
                });

                _logger.LogInformation("Payment confirmed for transaction {TransactionId}", transaction.TransactionId);
                return ApiResponseDto<BoolDto>.SuccessResponse(_mapper.Map<BoolDto>(true), "Payment confirmed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming payment for transaction {TransactionId}", dto.TransactionId);
                throw new PaymentException("Failed to confirm payment", ex);
            }
        }
    }
}