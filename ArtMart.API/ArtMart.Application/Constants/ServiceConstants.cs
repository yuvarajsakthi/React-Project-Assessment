namespace ArtMart.Application.Constants
{
    public static class ServiceConstants
    {
        public static class LogMessages
        {
            // Authentication
            public const string AttemptingArtistRegistration = "Attempting to register artist with email: {Email}";
            public const string AttemptingBidderRegistration = "Attempting to register bidder with email: {Email}";
            public const string LoginAttempt = "Login attempt for email: {Email}";
            public const string ArtistRegistrationValidationFailed = "Artist registration validation failed: {Errors}";
            public const string BidderRegistrationValidationFailed = "Bidder registration validation failed: {Errors}";
            public const string LoginValidationFailed = "Login validation failed: {Errors}";
            public const string RegistrationFailedEmailExists = "Registration failed - email already exists: {Email}";
            public const string FailedLoginAttempt = "Failed login attempt for email: {Email}";
            public const string ArtistRegisteredSuccessfully = "Artist registered successfully with ID: {UserId}";
            public const string BidderRegisteredSuccessfully = "Bidder registered successfully with ID: {UserId}";
            public const string SuccessfulLogin = "Successful login for user: {UserId}";

            // Email
            public const string SendingEmail = "Sending email to: {To} with subject: {Subject}";
            public const string EmailSentSuccessfully = "Email sent successfully to: {To}";
            public const string EmailSendFailed = "Failed to send email to: {To}. Error: {Message}";
        }

        public static class EmailTemplates
        {
            public const string WelcomeArtistBody = @"
                <h2>Welcome to ArtMart, {0}!</h2>
                <p>Your Artist account has been created successfully.</p>
                {1}
                <p>Start exploring amazing artworks and auctions!</p>";

            public const string WelcomeBidderBody = @"
                <h2>Welcome to ArtMart, {0}!</h2>
                <p>Your Bidder account has been created successfully.</p>
                <p>Start exploring amazing artworks and auctions!</p>";

            public const string InvoiceBody = @"
                <h2>Invoice for {0}</h2>
                <p>Dear {1},</p>
                <p>Thank you for your purchase!</p>
                <p>Amount: ${2}</p>
                <p>Invoice Number: {3}</p>
                <p>Transaction Date: {4:yyyy-MM-dd}</p>";

            public const string AuctionEndWinnerBody = @"
                <h2>Congratulations!</h2>
                <p>You won the auction for {0} with a bid of ${1}!</p>";

            public const string AuctionEndLoserBody = @"
                <h2>Auction Ended</h2>
                <p>The auction for {0} has ended. The winning bid was ${1}.</p>";

            public const string BidNotificationBody = @"
                <h2>New Bid on Your Artwork</h2>
                <p>Dear {0},</p>
                <p>A new bid of ${1} has been placed on your artwork '{2}' by {3}.</p>
                <p>Total bids: {4}</p>
                <p>Bid time: {5:yyyy-MM-dd HH:mm}</p>";

            public const string PaymentConfirmationBody = @"
                <h2>Payment Confirmed</h2>
                <p>Dear {0},</p>
                <p>Your payment for {1} has been confirmed.</p>
                <p>Amount: ${2}</p>
                <p>Payment Method: {3}</p>
                <p>Transaction ID: {4}</p>
                <p>Date: {5:yyyy-MM-dd HH:mm}</p>";

            public const string AuctionSubscriptionBody = @"
                <h2>Auction Notification Subscription Confirmed</h2>
                <p>Dear {0},</p>
                <p>You have successfully subscribed to receive notifications for the upcoming auction:</p>
                <div style='background-color: #f5f5f5; padding: 15px; margin: 10px 0; border-radius: 5px;'>
                    <h3>{1}</h3>
                    <p><strong>Auction Start Time:</strong> {2:yyyy-MM-dd HH:mm} UTC</p>
                </div>
                <p>We will notify you when this auction goes live so you can start bidding!</p>
                <p>Thank you for using ArtMart!</p>";

            public const string AuctionLiveBody = @"
                <h2 style='color: #e74c3c;'>🔴 Auction is Now LIVE!</h2>
                <p>Dear {0},</p>
                <p>The auction you requested to be notified about is now live and ready for bidding:</p>
                <div style='background-color: #e8f5e8; padding: 20px; margin: 15px 0; border-radius: 8px; border-left: 4px solid #27ae60;'>
                    <h3 style='color: #27ae60; margin-top: 0;'>{1}</h3>
                    <p style='font-size: 16px; margin: 10px 0;'><strong>Status:</strong> <span style='color: #e74c3c; font-weight: bold;'>LIVE AUCTION</span></p>
                    <p style='margin: 10px 0;'>Don't miss out - start bidding now!</p>
                </div>
                <div style='text-align: center; margin: 20px 0;'>
                    <a href='#' style='background-color: #e74c3c; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>BID NOW</a>
                </div>
                <p>Good luck with your bidding!</p>
                <p>Best regards,<br>The ArtMart Team</p>";

            public const string PaymentRequestBody = @"
                <h2>🎉 Congratulations! You Won the Auction!</h2>
                <p>Dear {0},</p>
                <p>You have successfully won the auction for <strong>{1}</strong>!</p>
                <div style='background-color: #f8f9fa; padding: 20px; margin: 15px 0; border-radius: 8px; border-left: 4px solid #28a745;'>
                    <h3 style='color: #28a745; margin-top: 0;'>Payment Details</h3>
                    <p><strong>Artwork:</strong> {1}</p>
                    <p><strong>Winning Bid Amount:</strong> ${2:F2}</p>
                    <p><strong>Payment Due:</strong> Within 48 hours</p>
                </div>
                <div style='text-align: center; margin: 20px 0;'>
                    <a href='#' style='background-color: #007bff; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>MAKE PAYMENT</a>
                </div>
                <p>Please complete your payment within 48 hours to secure your artwork. After successful payment, you will receive a receipt and further instructions for artwork delivery.</p>
                <p>Thank you for choosing ArtMart!</p>
                <p>Best regards,<br>The ArtMart Team</p>";
        }

        public static class EmailSubjects
        {
            public const string AuctionSubscriptionConfirmed = "Auction Notification Subscription Confirmed - {0}";
            public const string AuctionLiveNow = "🔴 LIVE NOW: {0} - Start Bidding!";
            public const string PaymentRequired = "Payment Required - {0}";
        }

        public static class Security
        {
            public const int SaltSize = 16;
            public const int HashSize = 32;
            public const int TotalHashSize = 48;
            public const int Pbkdf2Iterations = 100000;
        }

        public static class Jwt
        {
            public const int DefaultExpiryMinutes = 60;
        }
    }
}