using System.Globalization;

namespace ArtMart.Application.Helpers
{
    public static class IndianFormatHelper
    {
        private static readonly CultureInfo IndianCulture = new("en-IN");
        private static readonly TimeZoneInfo IstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        public static string FormatCurrency(decimal amount)
        {
            return amount.ToString("C", IndianCulture);
        }

        public static string FormatCurrencyWithoutSymbol(decimal amount)
        {
            return amount.ToString("N2", IndianCulture);
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd/MM/yyyy", IndianCulture);
        }

        public static string FormatDateTime(DateTime dateTime)
        {
            return dateTime.ToString("dd/MM/yyyy HH:mm", IndianCulture);
        }

        public static string FormatTime(DateTime time)
        {
            return time.ToString("HH:mm", IndianCulture);
        }

        public static DateTime ConvertToIst(DateTime utcDateTime)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, IstTimeZone);
        }

        public static DateTime GetIstNow()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IstTimeZone);
        }

        public static string FormatPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return string.Empty;

            // Remove any existing formatting
            var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());

            // Format as Indian phone number
            if (digits.Length == 10)
                return $"+91 {digits.Substring(0, 5)} {digits.Substring(5)}";
            
            if (digits.Length == 12 && digits.StartsWith("91"))
                return $"+{digits.Substring(0, 2)} {digits.Substring(2, 5)} {digits.Substring(7)}";

            return phoneNumber; // Return original if can't format
        }

        public static string GetIndianNumberFormat(long number)
        {
            return number.ToString("##,##,##0", IndianCulture);
        }

        public static string GetIndianNumberFormat(decimal number)
        {
            return number.ToString("##,##,##0.00", IndianCulture);
        }
    }
}