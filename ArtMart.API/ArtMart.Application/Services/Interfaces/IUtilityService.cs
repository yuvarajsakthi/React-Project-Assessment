using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IUtilityService
    {
        DecimalDto CalculateAuctionMinimumBid(DecimalDto currentBid, DecimalDto startingPrice);
        StringDto FormatAuctionTimeRemaining(DateTime endTime);
        BoolDto ValidateAuctionTiming(DateTime startTime, DateTime endTime);
        StringDto GenerateSecureToken(int length = 32);
        BoolDto ValidateEmailFormat(StringDto email);
        BoolDto ValidateAmountRange(DecimalDto amount);
        StringDto SanitizeUserInput(StringDto input);
        BoolDto IsAuctionCurrentlyActive(DateTime startTime, DateTime endTime);
    }
}