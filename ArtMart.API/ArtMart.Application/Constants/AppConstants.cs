namespace ArtMart.Application.Constants
{
    /// <summary>
    /// Application-wide constants for configuration and messages
    /// </summary>
    public static class AppConstants
    {
        public static class JwtSettings
        {
            public const string SecretKey = "JwtSettings:SecretKey";
            public const string Issuer = "JwtSettings:Issuer";
            public const string Audience = "JwtSettings:Audience";
            public const string ExpiryInMinutes = "JwtSettings:ExpiryInMinutes";
        }

        public static class EmailSettings
        {
            public const string SenderName = "EmailSettings:SenderName";
            public const string SenderEmail = "EmailSettings:SenderEmail";
            public const string SenderPassword = "EmailSettings:SenderPassword";
            public const string SmtpServer = "EmailSettings:SmtpServer";
            public const string SmtpPort = "EmailSettings:SmtpPort";
        }

        public static class ErrorMessages
        {
            // Authentication & Authorization
            public const string UserIdNotFound = "User ID not found in token";
            public const string InvalidCredentials = "Invalid email or password";
            public const string InvalidOtp = "Invalid OTP or user not found";
            public const string InvalidOrExpiredOtp = "Invalid or expired OTP";
            public const string InvalidOrExpiredRefreshToken = "Invalid or expired refresh token";
            public const string UserNotFound = "User not found";
            public const string EmailAlreadyExists = "Email address is already registered";
            public const string UnauthorizedAccess = "You are not authorized to perform this action";
            public const string AccountDeactivated = "Your account has been deactivated";
            
            // Validation
            public const string InvalidInput = "Invalid input provided";
            public const string RequiredFieldMissing = "Required field is missing";
            public const string InvalidEmailFormat = "Invalid email format";
            public const string WeakPassword = "Password does not meet security requirements";
            
            // Business Logic
            public const string ArtworkNotFound = "Artwork not found";
            public const string AuctionEnded = "Auction has already ended";
            public const string AuctionNotStarted = "Auction has not started yet";
            public const string InsufficientBid = "Bid amount is too low";
            public const string CannotBidOnOwnArtwork = "Cannot bid on your own artwork";
            
            // System
            public const string InternalServerError = "An internal server error occurred";
            public const string ServiceUnavailable = "Service is temporarily unavailable";
            public const string DatabaseError = "Database operation failed";
        }

        public static class SuccessMessages
        {
            public const string UserRegistered = "User registered successfully";
            public const string LoginSuccessful = "Login successful";
            public const string PasswordReset = "Password reset successfully";
            public const string OtpSent = "OTP sent successfully";
            public const string ArtworkCreated = "Artwork created successfully";
            public const string ArtworkUpdated = "Artwork updated successfully";
            public const string ArtworkDeleted = "Artwork deleted successfully";
            public const string BidPlaced = "Bid placed successfully";
            public const string AuctionEnded = "Auction ended successfully";
        }

        public static class Validation
        {
            public const int MinPasswordLength = 8;
            public const int MaxPasswordLength = 100;
            public const int MinNameLength = 2;
            public const int MaxNameLength = 50;
            public const int MaxEmailLength = 100;
            public const int MaxDescriptionLength = 500;
            public const int MaxTitleLength = 100;
        }

        public static class Caching
        {
            public const int DefaultCacheExpirationMinutes = 30;
            public const int ShortCacheExpirationMinutes = 5;
            public const int LongCacheExpirationMinutes = 120;
        }

        public static class Pagination
        {
            public const int DefaultPageSize = 20;
            public const int MaxPageSize = 100;
            public const int MinPageSize = 1;
        }

        public static class FileUpload
        {
            public const int MaxFileSizeBytes = 5 * 1024 * 1024; // 5MB
            public const int MaxImagesPerArtwork = 5;
            public static readonly string[] AllowedImageTypes = { "image/jpeg", "image/jpg", "image/png", "image/webp" };
        }
    }
}