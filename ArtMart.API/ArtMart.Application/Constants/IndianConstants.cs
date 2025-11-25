namespace ArtMart.Application.Constants
{
    public static class IndianConstants
    {
        public static class Currency
        {
            public const string Code = "INR";
            public const string Symbol = "₹";
            public const string Name = "Indian Rupee";
        }

        public static class TimeZone
        {
            public const string Id = "India Standard Time";
            public const string DisplayName = "India Standard Time (IST)";
            public const string Abbreviation = "IST";
            public const int UtcOffset = 5; // +05:30
        }

        public static class Culture
        {
            public const string Code = "en-IN";
            public const string HindiCode = "hi-IN";
            public const string DateFormat = "dd/MM/yyyy";
            public const string TimeFormat = "HH:mm";
            public const string DateTimeFormat = "dd/MM/yyyy HH:mm";
        }

        public static class PhoneNumber
        {
            public const string CountryCode = "+91";
            public const string Pattern = @"^(\+91|91)?[6-9]\d{9}$";
            public const int MinLength = 10;
            public const int MaxLength = 13; // Including country code
        }

        public static class Business
        {
            public const decimal MaxTransactionAmount = 83000000; // ₹8.3 Crores
            public const decimal MinBidAmount = 100; // ₹100
            public const int PaymentDeadlineHours = 48;
            public const decimal PlatformFeePercentage = 2.5m;
        }

        public static class Formatting
        {
            public const string NumberFormat = "##,##,##0"; // Indian number format (lakhs, crores)
            public const string CurrencyFormat = "##,##,##0.00"; // With decimals
            public const string LargeNumberSuffix = " Cr"; // Crores
        }
    }
}