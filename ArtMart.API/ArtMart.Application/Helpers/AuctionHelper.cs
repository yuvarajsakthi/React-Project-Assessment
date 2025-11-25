using ArtMart.Domain.Enums;

namespace ArtMart.Application.Helpers
{
    public static class AuctionHelper
    {
        public static bool IsAuctionActive(DateTime startTime, DateTime endTime)
        {
            var now = DateTimeHelper.UtcNow;
            return now >= startTime && now <= endTime;
        }

        public static AuctionStatus GetAuctionStatus(DateTime startTime, DateTime endTime)
        {
            var now = DateTimeHelper.UtcNow;
            if (now < startTime) return AuctionStatus.Upcoming;
            if (now >= startTime && now <= endTime) return AuctionStatus.Live;
            return AuctionStatus.Ended;
        }



        public static decimal CalculateMinimumBid(decimal currentBid, decimal startingPrice, decimal incrementPercentage = 0.05m)
        {
            var baseBid = currentBid > 0 ? currentBid : startingPrice;
            var increment = baseBid * incrementPercentage;
            return baseBid + Math.Max(increment, 1); // Minimum $1 increment
        }

        public static string FormatTimeRemaining(TimeSpan timeRemaining)
        {
            if (timeRemaining.TotalDays >= 1)
                return $"{(int)timeRemaining.TotalDays}d {timeRemaining.Hours}h {timeRemaining.Minutes}m";
            
            if (timeRemaining.TotalHours >= 1)
                return $"{timeRemaining.Hours}h {timeRemaining.Minutes}m";
            
            return $"{timeRemaining.Minutes}m {timeRemaining.Seconds}s";
        }

        public static bool IsValidBidAmount(decimal bidAmount, decimal currentBid, decimal startingPrice)
        {
            var minimumBid = CalculateMinimumBid(currentBid, startingPrice);
            return bidAmount >= minimumBid;
        }

        public static bool IsValidIncreasingBid(decimal newBidAmount, decimal? currentHighestBid, decimal startingPrice)
        {
            // If no current bid exists, new bid must be at least starting price
            if (currentHighestBid == null || currentHighestBid == 0)
            {
                return newBidAmount >= startingPrice;
            }
            
            // Once auction has bids, new bid must be higher than current highest bid
            return newBidAmount > currentHighestBid;
        }
    }
}