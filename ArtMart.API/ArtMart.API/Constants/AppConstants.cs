namespace ArtMart.API.Constants
{
    public static class AppConstants
    {
        public static class ConnectionStrings
        {
            public const string ArtMartDbConnection = "ArtMartDbConnection";
        }

        public static class JwtSettings
        {
            public const string SecretKey = "JwtSettings:SecretKey";
            public const string Issuer = "JwtSettings:Issuer";
            public const string Audience = "JwtSettings:Audience";
            public const string ExpiryInMinutes = "JwtSettings:ExpiryInMinutes";
        }

        public static class Policies
        {
            public const string AllowReact = "AllowReact";
        }

        public static class Origins
        {
            public const string ReactApp = "http://localhost:3000";
        }

        public static class Swagger
        {
            public const string Version = "v1";
            public const string Title = "ArtMart API";
            public const string Bearer = "Bearer";
            public const string Authorization = "Authorization";
            public const string JwtDescription = "JWT Authorization header using the Bearer scheme.";
        }

        public static class Roles
        {
            public const string Artist = "Artist";
            public const string Bidder = "Bidder";
        }

        public static class ClaimTypes
        {
            public const string NameIdentifier = System.Security.Claims.ClaimTypes.NameIdentifier;
            public const string Email = System.Security.Claims.ClaimTypes.Email;
            public const string Role = System.Security.Claims.ClaimTypes.Role;
        }

        public static class ErrorMessages
        {
            public const string UserIdNotFound = "User ID not found in token";
            public const string InvalidCredentials = "Invalid credentials";
            public const string InvalidOtp = "Invalid OTP or user not found";
            public const string BidWithdrawalNotImplemented = "Bid withdrawal not implemented";
        }

        public static class Routes
        {
            public const string ApiController = "api/[controller]";
            public const string ApiArtworks = "api/artworks";
            public const string ApiBids = "api/bids";
        }

        public static class Actions
        {
            public const string SendOtp = "send-otp";
            public const string Login = "login";
            public const string Register = "register";
            public const string Artist = "artist";
            public const string Bidder = "bidder";
            public const string Otp = "otp";
            public const string ResetPassword = "reset-password";
            public const string RefreshToken = "refresh-token";
            public const string Upload = "upload";
            public const string Mine = "mine";
            public const string Active = "active";
            public const string Upcoming = "upcoming";
            public const string Completed = "completed";
            public const string End = "end";
            public const string Place = "place";
            public const string Artwork = "artwork";
            public const string MyBids = "my-bids";
            public const string Highest = "highest";
        }

        public static class Logging
        {
            public const string LogPath = "Logs/artmart-log-.txt";
            public const string OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}";
        }

        public static class Hub
        {
            public const string AuctionHubPath = "/auctionHub";
        }
    }
}