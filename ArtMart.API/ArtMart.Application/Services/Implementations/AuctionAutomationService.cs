using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Domain.Enums;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class AuctionAutomationService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AuctionAutomationService> _logger;
        private readonly IMapper _mapper;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

        public AuctionAutomationService(IServiceProvider serviceProvider, ILogger<AuctionAutomationService> logger, IMapper mapper)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _mapper = mapper;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    await ProcessAuctionsAsync(scope.ServiceProvider);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in auction automation");
                }
                await Task.Delay(_checkInterval, stoppingToken);
            }
        }

        private async Task ProcessAuctionsAsync(IServiceProvider serviceProvider)
        {
            var bidService = serviceProvider.GetRequiredService<IBidService>();
            var transactionService = serviceProvider.GetRequiredService<ITransactionService>();
            var emailService = serviceProvider.GetRequiredService<IEmailService>();
            var userService = serviceProvider.GetRequiredService<IUserService>();
            var artworkRepository = serviceProvider.GetRequiredService<IArtworkRepository>();

            // Update auction statuses first
            await UpdateAuctionStatusesAsync(artworkRepository);

            // Get ended auctions needing winner notification using stored procedure
            var endedAuctions = await artworkRepository.GetEndedAuctionsForNotificationAsync();
            
            foreach (var endedAuction in endedAuctions)
            {
                var artworkDto = _mapper.Map<ArtworkDto>(endedAuction);
                await CompleteAuctionDto(artworkDto, bidService, transactionService, emailService, userService, serviceProvider);
                
                // Mark as winner notified using stored procedure
                await artworkRepository.MarkWinnerNotifiedAsync(endedAuction.ArtworkId);
            }
        }

        private async Task CompleteAuctionDto(ArtworkDto artwork, IBidService bidService, ITransactionService transactionService, 
            IEmailService emailService, IUserService userService, IServiceProvider serviceProvider)
        {
            try
            {
                // Use stored procedure to get highest bid
                var bidRepository = serviceProvider.GetRequiredService<IBidRepository>();
                var winningBidEntity = await bidRepository.GetHighestBidAsync(artwork.ArtworkId);
                if (winningBidEntity == null) return;

                var winningBid = _mapper.Map<BidDto>(winningBidEntity);

                // Send winner notification email - wait for artist to initiate payment
                var buyerResult = await userService.GetUserByIdAsync(_mapper.Map<IdDto>(winningBid.BidderId));
                var sellerResult = await userService.GetUserByIdAsync(_mapper.Map<IdDto>(artwork.ArtistId));

                if (buyerResult.Success && buyerResult.Data != null && sellerResult.Success && sellerResult.Data != null)
                {
                    var buyer = buyerResult.Data;
                    var seller = sellerResult.Data;
                    // Send winner email with payment details
                    await emailService.SendAuctionWinnerEmailAsync(new AuctionWinnerEmailDto
                    {
                        BidderEmail = buyer.Email,
                        BidderName = buyer.FullName,
                        ArtworkTitle = artwork.Title,
                        ArtistName = seller.FullName,
                        WinningBid = winningBid.BidAmount,
                        AuctionEndTime = artwork.AuctionEndTime,
                        ArtworkId = artwork.ArtworkId,
                        TotalBids = artwork.BidCount
                    });

                    // Send sale notification to artist
                    await emailService.SendArtistSaleNotificationEmailAsync(new ArtistSaleNotificationEmailDto
                    {
                        ArtistEmail = seller.Email,
                        ArtistName = seller.FullName,
                        ArtworkTitle = artwork.Title,
                        WinnerName = buyer.FullName,
                        FinalPrice = winningBid.BidAmount,
                        AuctionEndTime = artwork.AuctionEndTime,
                        ArtworkId = artwork.ArtworkId,
                        TotalBids = artwork.BidCount,
                        CommissionRate = 0.10m
                    });

                    // Send notifications
                    var notificationService = serviceProvider.GetRequiredService<INotificationService>();
                    await notificationService.CreateNotificationAsync(
                        _mapper.Map<IdDto>(buyer.UserId),
                        _mapper.Map<StringDto>($"Congratulations! You won '{artwork.Title}' with bid ₹{winningBid.BidAmount:F2}. The artist will initiate payment with UPI details.")
                    );
                    
                    await notificationService.CreateNotificationAsync(
                        _mapper.Map<IdDto>(seller.UserId),
                        _mapper.Map<StringDto>($"Your artwork '{artwork.Title}' sold to {buyer.FullName} for ₹{winningBid.BidAmount:F2}. Please initiate payment with your UPI ID.")
                    );

                    _logger.LogInformation("Winner and artist notifications sent for auction {ArtworkId}. Winner: {WinnerName}, Amount: {Amount}", 
                        artwork.ArtworkId, buyer.FullName, winningBid.BidAmount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing auction completion for artwork {ArtworkId}", artwork.ArtworkId);
            }
        }

        private async Task UpdateAuctionStatusesAsync(IArtworkRepository artworkRepository)
        {
            try
            {
                var allArtworks = await artworkRepository.GetAllAsync();
                var now = DateTimeHelper.UtcNow;
                
                foreach (var artwork in allArtworks.Where(a => a.IsActive))
                {
                    var newStatus = artwork.Status;
                    
                    if (artwork.AuctionStartTime <= now && artwork.AuctionEndTime > now && artwork.Status == AuctionStatus.Upcoming)
                    {
                        newStatus = AuctionStatus.Live;
                    }
                    else if (artwork.AuctionEndTime <= now && artwork.Status != AuctionStatus.Completed)
                    {
                        newStatus = AuctionStatus.Ended;
                    }
                    
                    if (newStatus != artwork.Status)
                    {
                        artwork.Status = newStatus;
                        await artworkRepository.UpdateAsync(artwork);
                        _logger.LogInformation("Updated artwork {ArtworkId} status to {Status}", artwork.ArtworkId, newStatus);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating auction statuses");
            }
        }
    }
}