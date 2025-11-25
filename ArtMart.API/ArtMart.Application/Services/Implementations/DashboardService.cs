using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Infrastructure.Repositories.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IArtworkRepository _artworkRepository;
        private readonly IBidRepository _bidRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(IArtworkRepository artworkRepository, IBidRepository bidRepository, 
            ITransactionRepository transactionRepository, IUserRepository userRepository, IMapper mapper, ILogger<DashboardService> logger)
        {
            _artworkRepository = artworkRepository;
            _bidRepository = bidRepository;
            _transactionRepository = transactionRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponseDto<ArtistDashboardDto>> GetArtistDashboardAsync(IdDto artistId)
        {
            _logger.LogInformation("Generating artist dashboard for: {ArtistId}", artistId.Id);
            
            var artworks = await _artworkRepository.GetAllAsync();
            var artistArtworks = artworks.Where(a => a.ArtistId == artistId.Id).ToList();
            
            var transactions = await _transactionRepository.GetAllAsync();
            var artistTransactions = transactions.Where(t => t.SellerId == artistId.Id).ToList();
            
            var bids = await _bidRepository.GetAllAsync();
            var artistBids = bids.Where(b => artistArtworks.Any(a => a.ArtworkId == b.ArtworkId)).ToList();

            var dashboard = new ArtistDashboardDto
            {
                TotalArtworks = artistArtworks.Count,
                ActiveAuctions = artistArtworks.Count(a => a.IsActive),
                SoldArtworks = artistTransactions.Count,
                TotalEarnings = artistTransactions.Sum(t => t.Amount),
                TotalBidsReceived = artistBids.Count,
                AverageSellingPrice = artistTransactions.Any() ? artistTransactions.Average(t => t.Amount) : 0,
                RecentArtworks = _mapper.Map<List<ArtworkDto>>(artistArtworks.OrderByDescending(a => a.CreatedAt).Take(5)),
                RecentSales = _mapper.Map<List<TransactionDto>>(artistTransactions.OrderByDescending(t => t.TransactionDate).Take(5)),
                MonthlyEarnings = GetMonthlyEarnings(artistTransactions),
                CategoryPerformance = GetCategoryPerformance(artistArtworks, artistTransactions)
            };

            _logger.LogInformation("Artist dashboard generated successfully for: {ArtistId}", artistId.Id);
            return ApiResponseDto<ArtistDashboardDto>.SuccessResponse(dashboard);
        }

        public async Task<ApiResponseDto<BidderDashboardDto>> GetBidderDashboardAsync(IdDto bidderId)
        {
            var bids = await _bidRepository.GetAllAsync();
            var bidderBids = bids.Where(b => b.BidderId == bidderId.Id).ToList();
            
            var transactions = await _transactionRepository.GetAllAsync();
            var bidderTransactions = transactions.Where(t => t.BuyerId == bidderId.Id).ToList();
            
            var artworks = (await _artworkRepository.GetAllAsync()).ToList();
            
            var auctionsJoined = bidderBids.Select(b => b.ArtworkId).Distinct().Count();
            var wonAuctions = bidderBids.Count(b => b.IsWinningBid);
            var activeBids = bidderBids.Count(b => artworks.Any(a => a.ArtworkId == b.ArtworkId && a.IsActive && a.AuctionEndTime > DateTime.UtcNow));
            var pendingTransactions = bidderTransactions.Where(t => t.Status == Domain.Enums.TransactionStatus.Pending).ToList();
            var completedTransactions = bidderTransactions.Where(t => t.Status == Domain.Enums.TransactionStatus.Completed).ToList();

            var dashboard = new BidderDashboardDto
            {
                TotalBids = bidderBids.Count,
                WonAuctions = wonAuctions,
                AuctionsJoined = auctionsJoined,
                TotalSpent = completedTransactions.Sum(t => t.Amount),
                ActiveBids = activeBids,
                AverageWinningBid = completedTransactions.Any() ? completedTransactions.Average(t => t.Amount) : 0,
                WinRate = auctionsJoined > 0 ? (double)wonAuctions / auctionsJoined * 100 : 0,
                HighestBid = bidderBids.Any() ? bidderBids.Max(b => b.BidAmount) : 0,
                AverageBidAmount = bidderBids.Any() ? bidderBids.Average(b => b.BidAmount) : 0,
                PendingPayments = pendingTransactions.Count,
                PendingPaymentAmount = pendingTransactions.Sum(t => t.Amount),
                FavoriteCategoriesCount = GetFavoriteCategoriesCount(bidderBids, artworks),
                MostActiveBiddingHour = GetMostActiveBiddingHour(bidderBids),
                RecentBids = _mapper.Map<List<BidDto>>(bidderBids.OrderByDescending(b => b.BidTime).Take(5)),
                RecentPurchases = _mapper.Map<List<TransactionDto>>(bidderTransactions.OrderByDescending(t => t.TransactionDate).Take(5)),
                WatchedArtworks = new List<ArtworkDto>(),
                RecentlyViewedArtworks = new List<ArtworkDto>(),
                MonthlySpending = GetMonthlySpending(bidderTransactions),
                BiddingActivity = GetBiddingActivity(bidderBids),
                CategoryBidding = GetCategoryBidding(bidderBids, artworks, bidderTransactions),
                BiddingPatterns = GetBiddingPatterns(bidderBids),
                Performance = GetBidderPerformance(bidderBids, bidderTransactions, artworks)
            };

            return ApiResponseDto<BidderDashboardDto>.SuccessResponse(dashboard);
        }

        private List<MonthlyEarningsDto> GetMonthlyEarnings(List<Domain.Entities.Transaction> transactions)
        {
            return transactions
                .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                .Select(g => new MonthlyEarningsDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Earnings = g.Sum(t => t.Amount),
                    SalesCount = g.Count()
                })
                .OrderBy(m => m.Year).ThenBy(m => m.Month)
                .Take(12)
                .ToList();
        }

        private List<MonthlySpendingDto> GetMonthlySpending(List<Domain.Entities.Transaction> transactions)
        {
            return transactions
                .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                .Select(g => new MonthlySpendingDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Spending = g.Sum(t => t.Amount),
                    PurchasesCount = g.Count()
                })
                .OrderBy(m => m.Year).ThenBy(m => m.Month)
                .Take(12)
                .ToList();
        }

        private List<CategoryPerformanceDto> GetCategoryPerformance(List<Domain.Entities.Artwork> artworks, List<Domain.Entities.Transaction> transactions)
        {
            return artworks
                .GroupBy(a => a.Category.ToString())
                .Select(g => new CategoryPerformanceDto
                {
                    Category = g.Key,
                    ArtworksCount = g.Count(),
                    SoldCount = transactions.Count(t => g.Any(a => a.ArtworkId == t.ArtworkId)),
                    TotalEarnings = transactions.Where(t => g.Any(a => a.ArtworkId == t.ArtworkId)).Sum(t => t.Amount),
                    AveragePrice = transactions.Where(t => g.Any(a => a.ArtworkId == t.ArtworkId)).Any() ? 
                                  transactions.Where(t => g.Any(a => a.ArtworkId == t.ArtworkId)).Average(t => t.Amount) : 0
                })
                .OrderByDescending(c => c.TotalEarnings)
                .ToList();
        }

        private List<BiddingActivityDto> GetBiddingActivity(List<Domain.Entities.Bid> bids)
        {
            return bids
                .GroupBy(b => new { b.BidTime.Year, b.BidTime.Month })
                .Select(g => new BiddingActivityDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    BidsPlaced = g.Count(),
                    AuctionsJoined = g.Select(b => b.ArtworkId).Distinct().Count(),
                    AuctionsWon = g.Count(b => b.IsWinningBid)
                })
                .OrderBy(b => b.Year).ThenBy(b => b.Month)
                .Take(12)
                .ToList();
        }

        public async Task<ApiResponseDto<ArtistAnalyticsDto>> GetArtistAnalyticsAsync(IdDto artistId)
        {
            var artworks = await _artworkRepository.GetAllAsync();
            var artistArtworks = artworks.Where(a => a.ArtistId == artistId.Id).ToList();
            
            var transactions = await _transactionRepository.GetAllAsync();
            var artistTransactions = transactions.Where(t => t.SellerId == artistId.Id).ToList();

            var monthlyEarnings = GetMonthlyEarnings(artistTransactions);
            var categoryPerformance = GetCategoryPerformance(artistArtworks, artistTransactions);

            var analytics = new ArtistAnalyticsDto
            {
                MonthlyEarnings = monthlyEarnings,
                CategoryPerformance = categoryPerformance,
                EarningsChart = monthlyEarnings.Select(m => new ChartDataDto
                {
                    Label = m.MonthName,
                    Value = m.Earnings,
                    Color = "#28a745"
                }).ToList(),
                CategoryChart = categoryPerformance.Select(c => new ChartDataDto
                {
                    Label = c.Category,
                    Value = c.TotalEarnings,
                    Color = GetRandomColor()
                }).ToList()
            };

            return ApiResponseDto<ArtistAnalyticsDto>.SuccessResponse(analytics);
        }

        public async Task<ApiResponseDto<BidderAnalyticsDto>> GetBidderAnalyticsAsync(IdDto bidderId)
        {
            var bids = await _bidRepository.GetAllAsync();
            var bidderBids = bids.Where(b => b.BidderId == bidderId.Id).ToList();
            
            var transactions = await _transactionRepository.GetAllAsync();
            var bidderTransactions = transactions.Where(t => t.BuyerId == bidderId.Id).ToList();

            var monthlySpending = GetMonthlySpending(bidderTransactions);
            var biddingActivity = GetBiddingActivity(bidderBids);

            var analytics = new BidderAnalyticsDto
            {
                MonthlySpending = monthlySpending,
                BiddingActivity = biddingActivity,
                SpendingChart = monthlySpending.Select(m => new ChartDataDto
                {
                    Label = m.MonthName,
                    Value = m.Spending,
                    Color = "#dc3545"
                }).ToList(),
                ActivityChart = biddingActivity.Select(b => new ChartDataDto
                {
                    Label = b.MonthName,
                    Value = b.BidsPlaced,
                    Color = "#007bff"
                }).ToList()
            };

            return ApiResponseDto<BidderAnalyticsDto>.SuccessResponse(analytics);
        }

        private string GetRandomColor()
        {
            var colors = new[] { "#007bff", "#28a745", "#dc3545", "#ffc107", "#17a2b8", "#6f42c1", "#e83e8c", "#fd7e14" };
            return colors[new Random().Next(colors.Length)];
        }

        private int GetFavoriteCategoriesCount(List<Domain.Entities.Bid> bids, List<Domain.Entities.Artwork> artworks)
        {
            return bids.Join(artworks, b => b.ArtworkId, a => a.ArtworkId, (b, a) => a.Category)
                      .GroupBy(c => c)
                      .Count();
        }

        private string GetMostActiveBiddingHour(List<Domain.Entities.Bid> bids)
        {
            if (!bids.Any()) return "N/A";
            
            var hourGroup = bids.GroupBy(b => b.BidTime.Hour)
                               .OrderByDescending(g => g.Count())
                               .FirstOrDefault();
            
            return hourGroup != null ? $"{hourGroup.Key:D2}:00" : "N/A";
        }

        private List<CategoryBiddingDto> GetCategoryBidding(List<Domain.Entities.Bid> bids, List<Domain.Entities.Artwork> artworks, List<Domain.Entities.Transaction> transactions)
        {
            return bids.Join(artworks, b => b.ArtworkId, a => a.ArtworkId, (b, a) => new { Bid = b, Artwork = a })
                      .GroupBy(x => x.Artwork.Category.ToString())
                      .Select(g => new CategoryBiddingDto
                      {
                          Category = g.Key,
                          BidsPlaced = g.Count(),
                          AuctionsJoined = g.Select(x => x.Artwork.ArtworkId).Distinct().Count(),
                          AuctionsWon = g.Count(x => x.Bid.IsWinningBid),
                          TotalSpent = transactions.Where(t => g.Any(x => x.Artwork.ArtworkId == t.ArtworkId)).Sum(t => t.Amount),
                          AverageBidAmount = g.Average(x => x.Bid.BidAmount),
                          WinRate = g.Any() ? (double)g.Count(x => x.Bid.IsWinningBid) / g.Select(x => x.Artwork.ArtworkId).Distinct().Count() * 100 : 0
                      })
                      .OrderByDescending(c => c.TotalSpent)
                      .ToList();
        }

        private List<BiddingPatternDto> GetBiddingPatterns(List<Domain.Entities.Bid> bids)
        {
            return bids.GroupBy(b => b.BidTime.Hour)
                      .Select(g => new BiddingPatternDto
                      {
                          Hour = g.Key,
                          BidsCount = g.Count(),
                          AverageBidAmount = g.Average(b => b.BidAmount),
                          SuccessRate = g.Any() ? (double)g.Count(b => b.IsWinningBid) / g.Count() * 100 : 0
                      })
                      .OrderBy(p => p.Hour)
                      .ToList();
        }

        private BidderPerformanceDto GetBidderPerformance(List<Domain.Entities.Bid> bids, List<Domain.Entities.Transaction> transactions, List<Domain.Entities.Artwork> artworks)
        {
            var winRate = bids.Any() ? (double)bids.Count(b => b.IsWinningBid) / bids.Select(b => b.ArtworkId).Distinct().Count() * 100 : 0;
            var averageBidAmount = bids.Any() ? bids.Average(b => b.BidAmount) : 0;
            
            var performance = new BidderPerformanceDto
            {
                PerformanceGrade = GetPerformanceGrade(winRate),
                BiddingStyle = GetBiddingStyle(averageBidAmount, bids.Count),
                AverageBidIncrement = GetAverageBidIncrement(bids),
                ConsecutiveWins = GetConsecutiveWins(bids),
                ConsecutiveLosses = GetConsecutiveLosses(bids),
                PreferredCategory = GetPreferredCategory(bids, artworks),
                PreferredPriceRange = GetPreferredPriceRange(bids),
                Strengths = GetStrengths(winRate, averageBidAmount),
                Recommendations = GetRecommendations(winRate, averageBidAmount)
            };

            return performance;
        }

        private string GetPerformanceGrade(double winRate)
        {
            if (winRate >= 80) return "A";
            if (winRate >= 60) return "B";
            if (winRate >= 40) return "C";
            if (winRate >= 20) return "D";
            return "F";
        }

        private string GetBiddingStyle(decimal averageBidAmount, int totalBids)
        {
            if (averageBidAmount > 50000) return "Aggressive";
            if (totalBids > 50) return "Strategic";
            return "Conservative";
        }

        private decimal GetAverageBidIncrement(List<Domain.Entities.Bid> bids)
        {
            var artworkBids = bids.GroupBy(b => b.ArtworkId)
                                 .Where(g => g.Count() > 1)
                                 .SelectMany(g => g.OrderBy(b => b.BidTime)
                                                  .Zip(g.OrderBy(b => b.BidTime).Skip(1), (prev, curr) => curr.BidAmount - prev.BidAmount))
                                 .ToList();
            
            return artworkBids.Any() ? artworkBids.Average() : 0;
        }

        private int GetConsecutiveWins(List<Domain.Entities.Bid> bids)
        {
            var orderedBids = bids.OrderBy(b => b.BidTime).ToList();
            int maxConsecutive = 0, current = 0;
            
            foreach (var bid in orderedBids)
            {
                if (bid.IsWinningBid)
                {
                    current++;
                    maxConsecutive = Math.Max(maxConsecutive, current);
                }
                else
                {
                    current = 0;
                }
            }
            
            return maxConsecutive;
        }

        private int GetConsecutiveLosses(List<Domain.Entities.Bid> bids)
        {
            var orderedBids = bids.OrderBy(b => b.BidTime).ToList();
            int maxConsecutive = 0, current = 0;
            
            foreach (var bid in orderedBids)
            {
                if (!bid.IsWinningBid)
                {
                    current++;
                    maxConsecutive = Math.Max(maxConsecutive, current);
                }
                else
                {
                    current = 0;
                }
            }
            
            return maxConsecutive;
        }

        private string GetPreferredCategory(List<Domain.Entities.Bid> bids, List<Domain.Entities.Artwork> artworks)
        {
            var categoryGroup = bids.Join(artworks, b => b.ArtworkId, a => a.ArtworkId, (b, a) => a.Category.ToString())
                                   .GroupBy(c => c)
                                   .OrderByDescending(g => g.Count())
                                   .FirstOrDefault();
            
            return categoryGroup?.Key ?? "Mixed";
        }

        private string GetPreferredPriceRange(List<Domain.Entities.Bid> bids)
        {
            if (!bids.Any()) return "N/A";
            
            var averageBid = bids.Average(b => b.BidAmount);
            
            if (averageBid < 10000) return "₹0 - ₹10,000";
            if (averageBid < 50000) return "₹10,000 - ₹50,000";
            if (averageBid < 100000) return "₹50,000 - ₹1,00,000";
            return "₹1,00,000+";
        }

        private List<string> GetStrengths(double winRate, decimal averageBidAmount)
        {
            var strengths = new List<string>();
            
            if (winRate > 60) strengths.Add("High success rate");
            if (averageBidAmount > 25000) strengths.Add("Confident bidder");
            if (winRate > 40 && averageBidAmount < 50000) strengths.Add("Strategic bidding");
            
            return strengths.Any() ? strengths : new List<string> { "Developing bidding skills" };
        }

        private List<string> GetRecommendations(double winRate, decimal averageBidAmount)
        {
            var recommendations = new List<string>();
            
            if (winRate < 30) recommendations.Add("Consider bidding on lower-priced items to build confidence");
            if (averageBidAmount < 5000) recommendations.Add("Explore higher-value artworks for better investment potential");
            if (winRate > 80) recommendations.Add("Consider diversifying into new categories");
            
            return recommendations.Any() ? recommendations : new List<string> { "Keep exploring and bidding!" };
        }
    }
}