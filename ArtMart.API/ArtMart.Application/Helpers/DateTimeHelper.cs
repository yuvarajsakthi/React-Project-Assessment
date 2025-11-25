namespace ArtMart.Application.Helpers
{
    public static class DateTimeHelper
    {
        private static readonly TimeZoneInfo IstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        
        public static DateTime UtcNow => IndianFormatHelper.GetIstNow();
        
        public static DateTime AddMinutes(int minutes) => UtcNow.AddMinutes(minutes);
        
        public static DateTime AddDays(int days) => UtcNow.AddDays(days);
        
        public static bool IsExpired(DateTime endTime) => UtcNow > endTime;
        
        public static bool HasStarted(DateTime startTime) => UtcNow >= startTime;
        
        public static TimeSpan GetTimeRemaining(DateTime endTime)
        {
            var remaining = endTime - UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }
    }
}