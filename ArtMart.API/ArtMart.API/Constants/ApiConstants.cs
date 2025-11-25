namespace ArtMart.API.Constants
{
    public static class ApiConstants
    {
        public static class Routes
        {
            public const string ApiController = "api/[controller]";
            public const string ApiArtworks = "api/artworks";
        }

        public static class Actions
        {
            public const string Register = "register";
            public const string Login = "login";
            public const string Artist = "artist";
            public const string Bidder = "bidder";
            public const string SendOtp = "send-otp";
            public const string ResetPassword = "reset-password";
            public const string RefreshToken = "refresh-token";
            public const string Upload = "upload";
            public const string Mine = "mine";
            public const string Active = "active";
            public const string Upcoming = "upcoming";
            public const string Completed = "completed";
            public const string End = "end";
            public const string SendPaymentOtp = "send-payment-otp";
        }

        public static class Roles
        {
            public const string Artist = "Artist";
            public const string Bidder = "Bidder";
        }

        public static class Messages
        {
            public const string WelcomeMessage = "Welcome to ArtMart API!";
            public const string ApiRunning = "ArtMart API is running!";
        }
    }
}