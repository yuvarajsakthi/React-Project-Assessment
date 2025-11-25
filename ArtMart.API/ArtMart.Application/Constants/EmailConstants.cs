namespace ArtMart.Application.Constants
{
    public static class EmailConstants
    {
        public static class Templates
        {
            public const string Welcome = "Welcome";
            public const string Invoice = "Invoice";
            public const string AuctionEnd = "AuctionEnd";
            public const string BidNotification = "BidNotification";
            public const string PaymentConfirmation = "PaymentConfirmation";
        }

        public static class Subjects
        {
            public const string WelcomeArtist = "Welcome to ArtMart - Artist Account Created";
            public const string WelcomeBidder = "Welcome to ArtMart - Bidder Account Created";
            public const string RegistrationCredentials = "🎉 Welcome to ArtMart - Your Account Credentials";
            public const string InvoiceSubject = "ArtMart Invoice - {0}";
            public const string AuctionEndedWinner = "Congratulations! You won the auction for {0}";
            public const string AuctionEndedLoser = "Auction ended for {0}";
            public const string NewBid = "New bid placed on your artwork: {0}";
            public const string PaymentConfirmed = "Payment confirmed for {0}";
            public const string AuctionWinner = "🎉 Congratulations! You Won '{0}' - Payment Required";
            public const string ArtistSaleNotification = "🎨 Great News! Your Artwork '{0}' Has Been Sold!";
            public const string TransactionInitiated = "📄 Transaction Initiated - Invoice for '{0}'";
            public const string PaymentCompletedBuyer = "✅ Payment Successful - Receipt for '{0}'";
            public const string PaymentCompletedArtist = "💰 Payment Received for '{0}' - Transaction Complete";
            public const string OutbidNotification = "⚠️ You've been outbid on '{0}'";
        }

        public static class ContentTypes
        {
            public const string Pdf = "application/pdf";
            public const string Html = "text/html";
        }

        public static class Placeholders
        {
            public const string UserName = "{0}";
            public const string ArtworkTitle = "{1}";
            public const string Amount = "{2}";
            public const string InvoiceNumber = "{3}";
            public const string Date = "{4}";
            public const string BidderName = "{5}";
        }
    }
}