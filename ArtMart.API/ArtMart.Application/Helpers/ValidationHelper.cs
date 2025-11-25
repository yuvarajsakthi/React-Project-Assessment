using ArtMart.Application.Constants;
using System.Text.RegularExpressions;

namespace ArtMart.Application.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            
            var emailRegex = new Regex(ValidationConstants.Patterns.EmailRegex, RegexOptions.IgnoreCase);
            return emailRegex.IsMatch(email);
        }

        public static bool IsValidPhoneNumber(string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return false;
            
            var phoneRegex = new Regex(IndianConstants.PhoneNumber.Pattern);
            return phoneRegex.IsMatch(phoneNumber);
        }

        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < ValidationConstants.Limits.StrongPasswordMinLength) return false;
            
            var hasUpper = password.Any(char.IsUpper);
            var hasLower = password.Any(char.IsLower);
            var hasDigit = password.Any(char.IsDigit);
            var hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));
            
            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        public static bool IsValidGuid(string guidString)
        {
            return Guid.TryParse(guidString, out var guid) && guid != Guid.Empty;
        }

        public static bool IsValidAmount(decimal amount)
        {
            return amount >= IndianConstants.Business.MinBidAmount && amount <= IndianConstants.Business.MaxTransactionAmount;
        }

        public static bool IsValidAuctionDuration(DateTime startTime, DateTime endTime)
        {
            var duration = endTime - startTime;
            return duration.TotalHours >= ValidationConstants.Limits.MinAuctionHours && duration.TotalDays <= ValidationConstants.Limits.MaxAuctionDays;
        }
    }
}