namespace ArtMart.Application.Templates
{
    public static class EmailTemplates
    {
        public static string GetWelcomeEmailTemplate(string userName, string role, string? galleryName)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Welcome to ArtMart</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 40px 30px; text-align: center; }}
        .content {{ padding: 40px 30px; }}
        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Welcome to ArtMart!</h1>
            <p>Your journey in the art world begins here</p>
        </div>
        <div class='content'>
            <p>Dear {userName},</p>
            <p>Welcome to ArtMart as a {role}!</p>
            {(role == "Artist" && !string.IsNullOrEmpty(galleryName) ? $"<p>Gallery: {galleryName}</p>" : "")}
            <p>We're excited to have you join our community.</p>
        </div>
        <div class='footer'>
            <p>ArtMart - Where Art Meets Passion</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetRegistrationCredentialsTemplate(string userName, string email, string password, string role, string? galleryName)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Your ArtMart Account Credentials</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 40px 30px; text-align: center; }}
        .content {{ padding: 40px 30px; }}
        .credentials {{ background: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎉 Welcome to ArtMart!</h1>
            <p>Your account has been created</p>
        </div>
        <div class='content'>
            <p>Dear {userName},</p>
            <p>Your ArtMart account has been successfully created as a {role}.</p>
            {(role == "Artist" && !string.IsNullOrEmpty(galleryName) ? $"<p><strong>Gallery:</strong> {galleryName}</p>" : "")}
            
            <div class='credentials'>
                <h3>Your Login Credentials:</h3>
                <p><strong>Email:</strong> {email}</p>
                <p><strong>Password:</strong> {password}</p>
            </div>
            
            <p>Please keep these credentials secure and change your password after first login.</p>
        </div>
        <div class='footer'>
            <p>ArtMart - Where Art Meets Passion</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetBidNotificationTemplate(string artistName, string artworkTitle, string bidderName, decimal bidAmount, int totalBids, DateTime bidTime)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Bid on Your Artwork</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #ffc107 0%, #fd7e14 100%); color: white; padding: 40px 30px; text-align: center; }}
        .content {{ padding: 40px 30px; }}
        .bid-info {{ background: #fff3cd; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔥 New Bid Alert!</h1>
            <p>Someone just bid on your artwork</p>
        </div>
        <div class='content'>
            <p>Dear {artistName},</p>
            <p>Great news! <strong>{bidderName}</strong> just placed a bid on your artwork <strong>{artworkTitle}</strong>.</p>
            
            <div class='bid-info'>
                <h3>Bid Details:</h3>
                <p><strong>Bid Amount:</strong> ₹{bidAmount:F2}</p>
                <p><strong>Total Bids:</strong> {totalBids}</p>
                <p><strong>Bid Time:</strong> {bidTime:yyyy-MM-dd HH:mm}</p>
            </div>
            
            <p>The auction is heating up! Keep an eye on your artwork's progress.</p>
        </div>
        <div class='footer'>
            <p>ArtMart - Where Art Meets Passion</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetPaymentRequestTemplate(string buyerName, string artworkTitle, decimal amount)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Payment Required</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #dc3545 0%, #c82333 100%); color: white; padding: 40px 30px; text-align: center; }}
        .content {{ padding: 40px 30px; }}
        .payment-info {{ background: #f8d7da; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #dc3545; }}
        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>💳 Payment Required</h1>
            <p>Complete your artwork purchase</p>
        </div>
        <div class='content'>
            <p>Dear {buyerName},</p>
            <p>Payment is required for your artwork purchase: <strong>{artworkTitle}</strong></p>
            
            <div class='payment-info'>
                <h3>Payment Details:</h3>
                <p><strong>Amount Due:</strong> ₹{amount:F2}</p>
                <p><strong>Payment Deadline:</strong> 48 hours from auction end</p>
            </div>
            
            <p>Please complete your payment to secure your artwork.</p>
        </div>
        <div class='footer'>
            <p>ArtMart - Secure Art Transactions</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetAuctionWinnerTemplate(string winnerName, string artworkTitle, decimal winningBid, DateTime auctionEndTime)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Congratulations! You Won the Auction</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 40px 30px; text-align: center; }}
        .content {{ padding: 40px 30px; }}
        .winner-info {{ background: #d4edda; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #28a745; }}
        .payment-info {{ background: #fff3cd; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #ffc107; }}
        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎉 Congratulations!</h1>
            <p>You won the auction!</p>
        </div>
        <div class='content'>
            <p>Dear {winnerName},</p>
            <p>Congratulations! You have successfully won the auction for <strong>{artworkTitle}</strong>.</p>
            
            <div class='winner-info'>
                <h3>Auction Results:</h3>
                <p><strong>Winning Bid:</strong> ₹{winningBid:F2}</p>
                <p><strong>Auction Ended:</strong> {auctionEndTime:yyyy-MM-dd HH:mm}</p>
            </div>
            
            <div class='payment-info'>
                <h3>💳 Next Steps:</h3>
                <p><strong>Payment Amount:</strong> ₹{winningBid:F2}</p>
                <p><strong>Payment Deadline:</strong> 48 hours from auction end</p>
                <p>The artist will initiate the payment process and provide UPI details for secure transaction.</p>
                <p>You will receive an invoice with payment instructions via email once the artist sets up the payment.</p>
            </div>
            
            <p>Thank you for participating in our auction. We'll notify you once payment details are available.</p>
        </div>
        <div class='footer'>
            <p>ArtMart - Where Art Meets Passion</p>
        </div>
    </div>
</body>
</html>";
        }
        
        public static string GetPaymentInitiatedTemplate(string buyerName, string artworkTitle, decimal amount, string artistUpi, string invoiceNumber)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Payment Instructions - Invoice {invoiceNumber}</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #007bff 0%, #0056b3 100%); color: white; padding: 40px 30px; text-align: center; }}
        .content {{ padding: 40px 30px; }}
        .payment-details {{ background: #e7f3ff; padding: 25px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #007bff; }}
        .upi-info {{ background: #d1ecf1; padding: 20px; border-radius: 8px; margin: 15px 0; text-align: center; }}
        .important {{ background: #fff3cd; padding: 15px; border-radius: 8px; margin: 15px 0; border-left: 4px solid #ffc107; }}
        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>💳 Payment Instructions</h1>
            <p>Complete your artwork purchase</p>
        </div>
        <div class='content'>
            <p>Dear {buyerName},</p>
            <p>The artist has initiated payment for your winning artwork: <strong>{artworkTitle}</strong></p>
            
            <div class='payment-details'>
                <h3>Payment Details:</h3>
                <p><strong>Invoice Number:</strong> {invoiceNumber}</p>
                <p><strong>Amount to Pay:</strong> ₹{amount:F2}</p>
                <p><strong>Payment Method:</strong> UPI</p>
            </div>
            
            <div class='upi-info'>
                <h3>🏦 Artist's UPI Details:</h3>
                <p><strong>UPI ID:</strong> {artistUpi}</p>
                <p>Use this UPI ID to make the payment</p>
            </div>
            
            <div class='important'>
                <h3>⚠️ Important Instructions:</h3>
                <ul>
                    <li>Payment must be completed within 48 hours</li>
                    <li>Use the invoice number as payment reference</li>
                    <li>Take a screenshot of successful payment</li>
                    <li>You'll receive a receipt once payment is confirmed</li>
                </ul>
            </div>
            
            <p>Please find the detailed invoice attached to this email.</p>
        </div>
        <div class='footer'>
            <p>ArtMart - Secure Art Transactions</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}