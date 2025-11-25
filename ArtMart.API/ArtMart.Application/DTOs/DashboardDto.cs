namespace ArtMart.Application.DTOs
{
    public class ArtistDashboardDto
    {
        public int TotalArtworks { get; set; }
        public int ActiveAuctions { get; set; }
        public int SoldArtworks { get; set; }
        public decimal TotalEarnings { get; set; }
        public int TotalBidsReceived { get; set; }
        public decimal AverageSellingPrice { get; set; }
        public List<ArtworkDto> RecentArtworks { get; set; } = new();
        public List<TransactionDto> RecentSales { get; set; } = new();
        public List<MonthlyEarningsDto> MonthlyEarnings { get; set; } = new();
        public List<CategoryPerformanceDto> CategoryPerformance { get; set; } = new();
    }

    public class BidderDashboardDto
    {
        // Core Statistics
        public int TotalBids { get; set; }
        public int WonAuctions { get; set; }
        public int ActiveBids { get; set; }
        public int AuctionsJoined { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageWinningBid { get; set; }
        public double WinRate { get; set; }
        
        // Additional Metrics
        public decimal HighestBid { get; set; }
        public decimal AverageBidAmount { get; set; }
        public int PendingPayments { get; set; }
        public decimal PendingPaymentAmount { get; set; }
        public int FavoriteCategoriesCount { get; set; }
        public string MostActiveBiddingHour { get; set; } = "N/A";
        
        // Recent Activity
        public List<BidDto> RecentBids { get; set; } = new();
        public List<TransactionDto> RecentPurchases { get; set; } = new();
        public List<ArtworkDto> WatchedArtworks { get; set; } = new();
        public List<ArtworkDto> RecentlyViewedArtworks { get; set; } = new();
        
        // Analytics Data
        public List<MonthlySpendingDto> MonthlySpending { get; set; } = new();
        public List<BiddingActivityDto> BiddingActivity { get; set; } = new();
        public List<CategoryBiddingDto> CategoryBidding { get; set; } = new();
        public List<BiddingPatternDto> BiddingPatterns { get; set; } = new();
        
        // Performance Insights
        public BidderPerformanceDto Performance { get; set; } = new();
    }

    public class MonthlyEarningsDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Earnings { get; set; }
        public int SalesCount { get; set; }
        public string MonthName => new DateTime(Year, Month, 1).ToString("MMM yyyy");
    }

    public class MonthlySpendingDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Spending { get; set; }
        public int PurchasesCount { get; set; }
        public string MonthName => new DateTime(Year, Month, 1).ToString("MMM yyyy");
    }

    public class CategoryPerformanceDto
    {
        public string Category { get; set; } = null!;
        public int ArtworksCount { get; set; }
        public int SoldCount { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public class BiddingActivityDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int BidsPlaced { get; set; }
        public int AuctionsJoined { get; set; }
        public int AuctionsWon { get; set; }
        public string MonthName => new DateTime(Year, Month, 1).ToString("MMM yyyy");
    }

    public class ArtistAnalyticsDto
    {
        public List<MonthlyEarningsDto> MonthlyEarnings { get; set; } = new();
        public List<CategoryPerformanceDto> CategoryPerformance { get; set; } = new();
        public List<ChartDataDto> EarningsChart { get; set; } = new();
        public List<ChartDataDto> CategoryChart { get; set; } = new();
    }

    public class BidderAnalyticsDto
    {
        public List<MonthlySpendingDto> MonthlySpending { get; set; } = new();
        public List<BiddingActivityDto> BiddingActivity { get; set; } = new();
        public List<ChartDataDto> SpendingChart { get; set; } = new();
        public List<ChartDataDto> ActivityChart { get; set; } = new();
    }

    public class ChartDataDto
    {
        public string Label { get; set; } = null!;
        public decimal Value { get; set; }
        public string Color { get; set; } = "#007bff";
    }

    // New DTOs for Enhanced Bidder Dashboard
    public class CategoryBiddingDto
    {
        public string Category { get; set; } = null!;
        public int BidsPlaced { get; set; }
        public int AuctionsJoined { get; set; }
        public int AuctionsWon { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageBidAmount { get; set; }
        public double WinRate { get; set; }
    }

    public class BiddingPatternDto
    {
        public int Hour { get; set; }
        public int BidsCount { get; set; }
        public decimal AverageBidAmount { get; set; }
        public double SuccessRate { get; set; }
        public string TimeLabel => $"{Hour:D2}:00";
    }

    public class BidderPerformanceDto
    {
        public string PerformanceGrade { get; set; } = "N/A"; // A, B, C, D based on win rate
        public string BiddingStyle { get; set; } = "N/A"; // Conservative, Aggressive, Strategic
        public decimal AverageBidIncrement { get; set; }
        public int ConsecutiveWins { get; set; }
        public int ConsecutiveLosses { get; set; }
        public string PreferredCategory { get; set; } = "N/A";
        public string PreferredPriceRange { get; set; } = "N/A";
        public List<string> Strengths { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
    }

    public class BidderInsightDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Type { get; set; } = "info"; // success, warning, info, danger
        public string Icon { get; set; } = "📊";
    }

}