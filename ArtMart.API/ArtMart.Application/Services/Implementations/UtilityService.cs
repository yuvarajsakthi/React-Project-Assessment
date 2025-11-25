using ArtMart.Application.DTOs;
using ArtMart.Application.Helpers;
using ArtMart.Application.Services.Interfaces;

namespace ArtMart.Application.Services.Implementations
{
    public class UtilityService : IUtilityService
    {
        public DecimalDto CalculateAuctionMinimumBid(DecimalDto currentBid, DecimalDto startingPrice)
        {
            var minimumBid = AuctionHelper.CalculateMinimumBid(currentBid.Value, startingPrice.Value);
            return new DecimalDto { Value = minimumBid };
        }

        public StringDto FormatAuctionTimeRemaining(DateTime endTime)
        {
            var timeRemaining = DateTimeHelper.GetTimeRemaining(endTime);
            var formatted = AuctionHelper.FormatTimeRemaining(timeRemaining);
            return new StringDto { Value = formatted };
        }

        public BoolDto ValidateAuctionTiming(DateTime startTime, DateTime endTime)
        {
            var isValid = ValidationHelper.IsValidAuctionDuration(startTime, endTime);
            return new BoolDto { Value = isValid };
        }

        public StringDto GenerateSecureToken(int length = 32)
        {
            var token = SecurityHelper.GenerateSecureToken(length);
            return new StringDto { Value = token };
        }

        public BoolDto ValidateEmailFormat(StringDto email)
        {
            var isValid = ValidationHelper.IsValidEmail(email.Value);
            return new BoolDto { Value = isValid };
        }

        public BoolDto ValidateAmountRange(DecimalDto amount)
        {
            var isValid = ValidationHelper.IsValidAmount(amount.Value);
            return new BoolDto { Value = isValid };
        }

        public StringDto SanitizeUserInput(StringDto input)
        {
            var sanitized = SecurityHelper.SanitizeInput(input.Value);
            return new StringDto { Value = sanitized };
        }

        public BoolDto IsAuctionCurrentlyActive(DateTime startTime, DateTime endTime)
        {
            var isActive = AuctionHelper.IsAuctionActive(startTime, endTime);
            return new BoolDto { Value = isActive };
        }
    }
}