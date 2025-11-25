using ArtMart.Application.Constants;
using ArtMart.Application.DTOs;
using ArtMart.Application.Services.Interfaces;
using ArtMart.Application.Templates;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace ArtMart.Application.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<BoolDto> SendEmailAsync(EmailDto emailDto)
        {
            _logger.LogInformation(ServiceConstants.LogMessages.SendingEmail, emailDto.To, emailDto.Subject);
            
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_configuration[AppConstants.EmailSettings.SenderName], _configuration[AppConstants.EmailSettings.SenderEmail]));
                message.To.Add(new MailboxAddress("", emailDto.To));
                message.Subject = emailDto.Subject;

                var bodyBuilder = new BodyBuilder();
                if (emailDto.IsHtml)
                    bodyBuilder.HtmlBody = emailDto.Body;
                else
                    bodyBuilder.TextBody = emailDto.Body;

                if (emailDto.Attachments != null)
                {
                    foreach (var attachment in emailDto.Attachments)
                    {
                        bodyBuilder.Attachments.Add(attachment.FileName, attachment.Content, ContentType.Parse(attachment.ContentType));
                    }
                }

                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_configuration[AppConstants.EmailSettings.SmtpServer], int.Parse(_configuration[AppConstants.EmailSettings.SmtpPort]!), SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_configuration[AppConstants.EmailSettings.SenderEmail], _configuration[AppConstants.EmailSettings.SenderPassword]);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation(ServiceConstants.LogMessages.EmailSentSuccessfully, emailDto.To);
                return new BoolDto { Value = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ServiceConstants.LogMessages.EmailSendFailed, emailDto.To, ex.Message);
                return new BoolDto { Value = false };
            }
        }

        public async Task<BoolDto> SendWelcomeEmailAsync(WelcomeEmailDto dto)
        {
            var subject = dto.Role.ToString() == "Artist" 
                ? EmailConstants.Subjects.WelcomeArtist 
                : EmailConstants.Subjects.WelcomeBidder;

            var body = EmailTemplates.GetWelcomeEmailTemplate(dto.UserName, dto.Role.ToString(), dto.GalleryName);

            var emailDto = new EmailDto
            {
                To = dto.Email,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendRegistrationCredentialsEmailAsync(RegistrationCredentialsEmailDto dto)
        {
            var body = EmailTemplates.GetRegistrationCredentialsTemplate(
                dto.UserName, dto.Email, dto.Password, dto.Role.ToString(), dto.GalleryName);

            var emailDto = new EmailDto
            {
                To = dto.Email,
                Subject = EmailConstants.Subjects.RegistrationCredentials,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }



        public async Task<BoolDto> SendAuctionEndEmailAsync(AuctionEndEmailDto dto)
        {
            var subject = dto.IsWinner 
                ? string.Format(EmailConstants.Subjects.AuctionEndedWinner, dto.ArtworkTitle)
                : string.Format(EmailConstants.Subjects.AuctionEndedLoser, dto.ArtworkTitle);

            var body = dto.IsWinner
                ? $@"<h2>Congratulations!</h2>
                     <p>You won the auction for {dto.ArtworkTitle} with a bid of ₹{dto.WinningBid}!</p>"
                : $@"<h2>Auction Ended</h2>
                     <p>The auction for {dto.ArtworkTitle} has ended. The winning bid was ₹{dto.WinningBid}.</p>";

            var emailDto = new EmailDto
            {
                To = dto.Email,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendBidNotificationEmailAsync(BidNotificationEmailDto dto)
        {
            var subject = string.Format(EmailConstants.Subjects.NewBid, dto.ArtworkTitle);
            var body = EmailTemplates.GetBidNotificationTemplate(
                dto.ArtistName, dto.ArtworkTitle, dto.BidderName, dto.NewBidAmount, dto.TotalBids, dto.BidTime);

            var emailDto = new EmailDto
            {
                To = dto.ArtistEmail,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }



        public async Task<BoolDto> SendAuctionSubscriptionConfirmationAsync(string email, string bidderName, string artworkTitle, DateTime auctionStartTime)
        {
            var subject = $"Auction Notification Subscription Confirmed - {artworkTitle}";
            var body = $@"
                <h2>Auction Notification Subscription Confirmed</h2>
                <p>Dear {bidderName},</p>
                <p>You have successfully subscribed to receive notifications for the upcoming auction:</p>
                <div style='background-color: #f5f5f5; padding: 15px; margin: 10px 0; border-radius: 5px;'>
                    <h3>{artworkTitle}</h3>
                    <p><strong>Auction Start Time:</strong> {auctionStartTime:yyyy-MM-dd HH:mm} UTC</p>
                </div>
                <p>We will notify you when this auction goes live so you can start bidding!</p>
                <p>Thank you for using ArtMart!</p>";

            var emailDto = new EmailDto
            {
                To = email,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendAuctionLiveNotificationAsync(string email, string bidderName, string artworkTitle, Guid artworkId)
        {
            var subject = $"🔴 LIVE NOW: {artworkTitle} - Start Bidding!";
            var body = $@"
                <h2 style='color: #e74c3c;'>🔴 Auction is Now LIVE!</h2>
                <p>Dear {bidderName},</p>
                <p>The auction you requested to be notified about is now live and ready for bidding:</p>
                <div style='background-color: #e8f5e8; padding: 20px; margin: 15px 0; border-radius: 8px; border-left: 4px solid #27ae60;'>
                    <h3 style='color: #27ae60; margin-top: 0;'>{artworkTitle}</h3>
                    <p style='font-size: 16px; margin: 10px 0;'><strong>Status:</strong> <span style='color: #e74c3c; font-weight: bold;'>LIVE AUCTION</span></p>
                    <p style='margin: 10px 0;'>Don't miss out - start bidding now!</p>
                </div>
                <div style='text-align: center; margin: 20px 0;'>
                    <a href='#' style='background-color: #e74c3c; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>BID NOW</a>
                </div>
                <p>Good luck with your bidding!</p>
                <p>Best regards,<br>The ArtMart Team</p>";

            var emailDto = new EmailDto
            {
                To = email,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendPaymentRequestEmailAsync(PaymentRequestEmailDto dto)
        {
            var subject = $"Payment Required - {dto.ArtworkTitle}";
            var body = EmailTemplates.GetPaymentRequestTemplate(dto.BuyerName, dto.ArtworkTitle, dto.Amount);

            var emailDto = new EmailDto
            {
                To = dto.BuyerEmail,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendAuctionWinnerEmailAsync(AuctionWinnerEmailDto dto)
        {
            var subject = string.Format(EmailConstants.Subjects.AuctionWinner, dto.ArtworkTitle);
            var body = EmailTemplates.GetAuctionWinnerTemplate(dto.BidderName, dto.ArtworkTitle, dto.WinningBid, dto.AuctionEndTime);

            var emailDto = new EmailDto
            {
                To = dto.BidderEmail,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendArtistSaleNotificationEmailAsync(ArtistSaleNotificationEmailDto dto)
        {
            var subject = string.Format(EmailConstants.Subjects.ArtistSaleNotification, dto.ArtworkTitle);
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; background-color: #f5f5f5; }}
                        .container {{ max-width: 650px; margin: 0 auto; background: white; box-shadow: 0 0 20px rgba(0,0,0,0.1); }}
                        .header {{ background: linear-gradient(135deg, #ff6b6b 0%, #ee5a24 100%); color: white; padding: 40px 30px; text-align: center; }}
                        .header h1 {{ margin: 0; font-size: 28px; font-weight: 300; }}
                        .header .celebration {{ font-size: 48px; margin-bottom: 10px; }}
                        .content {{ padding: 40px 30px; }}
                        .artwork-card {{ background: #f8f9fa; border-radius: 12px; padding: 25px; margin: 25px 0; border-left: 5px solid #ff6b6b; }}
                        .artwork-title {{ font-size: 24px; font-weight: bold; color: #2c3e50; margin-bottom: 10px; }}
                        .buyer-name {{ color: #6c757d; font-size: 16px; margin-bottom: 15px; }}
                        .price-section {{ background: linear-gradient(135deg, #ff6b6b, #ee5a24); color: white; padding: 20px; border-radius: 8px; text-align: center; margin: 20px 0; }}
                        .final-price {{ font-size: 36px; font-weight: bold; margin: 0; }}
                        .price-label {{ font-size: 14px; opacity: 0.9; margin-bottom: 5px; }}
                        .earnings-section {{ background: linear-gradient(135deg, #00b894, #00cec9); color: white; padding: 20px; border-radius: 8px; text-align: center; margin: 20px 0; }}
                        .earnings-amount {{ font-size: 32px; font-weight: bold; margin: 0; }}
                        .commission-note {{ font-size: 12px; opacity: 0.9; margin-top: 5px; }}
                        .stats-grid {{ display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 15px; margin: 25px 0; }}
                        .stat-item {{ text-align: center; padding: 15px; background: #e9ecef; border-radius: 8px; }}
                        .stat-number {{ font-size: 20px; font-weight: bold; color: #495057; }}
                        .stat-label {{ font-size: 11px; color: #6c757d; text-transform: uppercase; }}
                        .success-message {{ background: #d4edda; border: 1px solid #c3e6cb; border-radius: 8px; padding: 25px; margin: 30px 0; text-align: center; }}
                        .success-message h3 {{ color: #155724; margin-top: 0; }}
                        .next-steps {{ background: #fff3cd; border: 1px solid #ffeaa7; border-radius: 8px; padding: 20px; margin: 25px 0; }}
                        .next-steps h3 {{ color: #856404; margin-top: 0; }}
                        .next-steps ul {{ margin: 0; padding-left: 20px; }}
                        .next-steps li {{ margin: 8px 0; color: #856404; }}
                        .payout-info {{ background: #e2e3e5; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                        .payout-info h4 {{ color: #383d41; margin-top: 0; }}
                        .footer {{ background: #343a40; color: #adb5bd; padding: 30px; text-align: center; }}
                        .footer h3 {{ color: white; margin-top: 0; }}
                        .social-links {{ margin: 20px 0; }}
                        .social-links a {{ color: #6c757d; text-decoration: none; margin: 0 10px; }}
                        @media (max-width: 600px) {{
                            .stats-grid {{ grid-template-columns: 1fr; }}
                            .container {{ margin: 0; }}
                            .content {{ padding: 20px; }}
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <div class='celebration'>🎉</div>
                            <h1>Congratulations!</h1>
                            <p>Your artwork has been sold!</p>
                        </div>
                        
                        <div class='content'>
                            <div class='artwork-card'>
                                <div class='artwork-title'>{dto.ArtworkTitle}</div>
                                <div class='buyer-name'>Sold to: {dto.WinnerName}</div>
                                
                                <div class='price-section'>
                                    <div class='price-label'>FINAL SALE PRICE</div>
                                    <div class='final-price'>₹{dto.FinalPrice:F2}</div>
                                </div>
                                
                                <div class='earnings-section'>
                                    <div class='price-label'>YOUR EARNINGS</div>
                                    <div class='earnings-amount'>₹{dto.ArtistEarnings:F2}</div>
                                    <div class='commission-note'>After {dto.CommissionRate:P0} platform fee</div>
                                </div>
                                
                                <div class='stats-grid'>
                                    <div class='stat-item'>
                                        <div class='stat-number'>{dto.TotalBids}</div>
                                        <div class='stat-label'>Total Bids</div>
                                    </div>
                                    <div class='stat-item'>
                                        <div class='stat-number'>{dto.AuctionEndTime:MMM dd}</div>
                                        <div class='stat-label'>Sale Date</div>
                                    </div>
                                    <div class='stat-item'>
                                        <div class='stat-number'>{dto.CommissionRate:P0}</div>
                                        <div class='stat-label'>Platform Fee</div>
                                    </div>
                                </div>
                            </div>
                            
                            <div class='success-message'>
                                <h3>✅ Sale Completed Successfully!</h3>
                                <p>Your artwork has found its new home with {dto.WinnerName}. The buyer will complete payment within 48 hours.</p>
                            </div>
                            
                            <div class='payout-info'>
                                <h4>💰 Payment & Payout Information</h4>
                                <p><strong>Buyer Payment:</strong> The buyer has 48 hours to complete payment</p>
                                <p><strong>Your Payout:</strong> You'll receive ₹{dto.ArtistEarnings:F2} within 3-5 business days after buyer payment confirmation</p>
                                <p><strong>Payment Method:</strong> Funds will be transferred to your registered bank account</p>
                            </div>
                            
                            <div class='next-steps'>
                                <h3>📝 What Happens Next?</h3>
                                <ul>
                                    <li><strong>Buyer Payment:</strong> {dto.WinnerName} will complete payment within 48 hours</li>
                                    <li><strong>Delivery Coordination:</strong> We'll help coordinate artwork delivery</li>
                                    <li><strong>Payment Processing:</strong> Your earnings will be processed after buyer payment</li>
                                    <li><strong>Payout:</strong> Receive your funds within 3-5 business days</li>
                                    <li><strong>Feedback:</strong> Both parties can leave reviews after completion</li>
                                </ul>
                            </div>
                            
                            <p>Dear {dto.ArtistName},</p>
                            <p>We're excited to share the fantastic news that your artwork <strong>{dto.ArtworkTitle}</strong> has been sold for <strong>₹{dto.FinalPrice:F2}</strong>!</p>
                            
                            <p>This was a competitive auction with {dto.TotalBids} bids, demonstrating the high demand for your artistic work. The winning bidder, {dto.WinnerName}, clearly recognized the value and beauty of your creation.</p>
                            
                            <p>After our platform fee of {dto.CommissionRate:P0}, you'll receive <strong>₹{dto.ArtistEarnings:F2}</strong>. We'll process your payout once the buyer completes their payment.</p>
                            
                            <p>Thank you for being part of the ArtMart community. We look forward to helping you sell more of your amazing artwork!</p>
                        </div>
                        
                        <div class='footer'>
                            <h3>Thank you for choosing ArtMart!</h3>
                            <p>We're proud to support artists like you.</p>
                            <div class='social-links'>
                                <a href='#'>Artist Dashboard</a> |
                                <a href='#'>Upload New Art</a> |
                                <a href='#'>Support</a>
                            </div>
                            <p><small>ArtMart - Empowering Artists Worldwide</small></p>
                        </div>
                    </div>
                </body>
                </html>";

            var emailDto = new EmailDto
            {
                To = dto.ArtistEmail,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }



        public async Task<BoolDto> SendPaymentCompletedBuyerEmailAsync(PaymentCompletedBuyerEmailDto dto)
        {
            var subject = string.Format(EmailConstants.Subjects.PaymentCompletedBuyer, dto.ArtworkTitle);
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f5f5f5; margin: 0; padding: 0; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: #28a745; color: white; padding: 30px; text-align: center; }}
                        .content {{ padding: 30px; }}
                        .success-box {{ background: #d4edda; border: 2px solid #28a745; border-radius: 8px; padding: 20px; margin: 20px 0; text-align: center; }}
                        .amount {{ font-size: 24px; font-weight: bold; color: #28a745; }}
                        .next-steps {{ background: #e2e3e5; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>✅ Payment Successful!</h1>
                            <p>Your artwork purchase is complete</p>
                        </div>
                        <div class='content'>
                            <p>Dear {dto.BuyerName},</p>
                            
                            <div class='success-box'>
                                <h3>🎉 Congratulations!</h3>
                                <p>Your payment for <strong>{dto.ArtworkTitle}</strong> has been successfully processed.</p>
                                <p><strong>Amount Paid:</strong> <span class='amount'>₹{dto.Amount:F2}</span></p>
                                <p><strong>Transaction ID:</strong> {dto.TransactionReference}</p>
                                <p><strong>Payment Date:</strong> {dto.PaymentDate:yyyy-MM-dd HH:mm}</p>
                            </div>
                            
                            <div class='next-steps'>
                                <h4>What's Next?</h4>
                                <ul>
                                    <li>We'll coordinate with the artist for artwork delivery</li>
                                    <li>You'll receive delivery details within 24-48 hours</li>
                                    <li>Your certificate of authenticity will be included</li>
                                </ul>
                            </div>
                            
                            <p>Your payment receipt is attached to this email for your records.</p>
                            <p>Thank you for your purchase!</p>
                        </div>
                    </div>
                </body>
                </html>";

            var attachments = new List<EmailAttachmentDto>
            {
                new EmailAttachmentDto
                {
                    FileName = $"Receipt_{dto.TransactionReference}.pdf",
                    Content = !string.IsNullOrEmpty(dto.ReceiptPdf) ? Convert.FromBase64String(dto.ReceiptPdf) : Array.Empty<byte>(),
                    ContentType = EmailConstants.ContentTypes.Pdf
                }
            };

            if (!string.IsNullOrEmpty(dto.ArtworkImage))
            {
                attachments.Add(new EmailAttachmentDto
                {
                    FileName = $"{dto.ArtworkTitle.Replace(" ", "_")}_Artwork.jpg",
                    Content = Convert.FromBase64String(dto.ArtworkImage),
                    ContentType = "image/jpeg"
                });
            }

            var emailDto = new EmailDto
            {
                To = dto.BuyerEmail,
                Subject = subject,
                Body = body,
                IsHtml = true,
                Attachments = attachments
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendPaymentCompletedArtistEmailAsync(PaymentCompletedArtistEmailDto dto)
        {
            var subject = string.Format(EmailConstants.Subjects.PaymentCompletedArtist, dto.ArtworkTitle);
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f5f5f5; margin: 0; padding: 0; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: #17a2b8; color: white; padding: 30px; text-align: center; }}
                        .content {{ padding: 30px; }}
                        .payment-box {{ background: #d1ecf1; border: 2px solid #17a2b8; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                        .earnings {{ font-size: 24px; font-weight: bold; color: #17a2b8; }}
                        .payout-info {{ background: #fff3cd; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>💰 Payment Received!</h1>
                            <p>Your artwork sale is complete</p>
                        </div>
                        <div class='content'>
                            <p>Dear {dto.ArtistName},</p>
                            
                            <div class='payment-box'>
                                <h3>✅ Payment Confirmed</h3>
                                <p><strong>Artwork:</strong> {dto.ArtworkTitle}</p>
                                <p><strong>Buyer:</strong> {dto.BuyerName}</p>
                                <p><strong>Sale Amount:</strong> ₹{dto.Amount:F2}</p>
                                <p><strong>Your Earnings:</strong> <span class='earnings'>₹{dto.ArtistEarnings:F2}</span></p>
                                <p><strong>Transaction ID:</strong> {dto.TransactionReference}</p>
                                <p><strong>Payment Date:</strong> {dto.PaymentDate:yyyy-MM-dd HH:mm}</p>
                            </div>
                            
                            <div class='payout-info'>
                                <h4>💳 Payout Information</h4>
                                <p>Your earnings will be transferred to your registered account within 3-5 business days.</p>
                                <p>You'll receive a separate notification once the payout is processed.</p>
                            </div>
                            
                            <p>The payment receipt is attached for your records. Please coordinate with the buyer for artwork delivery.</p>
                            <p>Thank you for being part of ArtMart!</p>
                        </div>
                    </div>
                </body>
                </html>";

            var attachments = new List<EmailAttachmentDto>();
            if (!string.IsNullOrEmpty(dto.PaymentReceiptPdf))
            {
                attachments.Add(new EmailAttachmentDto
                {
                    FileName = $"Payment_Receipt_{dto.TransactionReference}.pdf",
                    Content = Convert.FromBase64String(dto.PaymentReceiptPdf),
                    ContentType = EmailConstants.ContentTypes.Pdf
                });
            }

            var emailDto = new EmailDto
            {
                To = dto.ArtistEmail,
                Subject = subject,
                Body = body,
                IsHtml = true,
                Attachments = attachments
            };

            return await SendEmailAsync(emailDto);
        }



        public async Task<BoolDto> SendOutbidNotificationEmailAsync(OutbidNotificationEmailDto dto)
        {
            var subject = string.Format(EmailConstants.Subjects.OutbidNotification, dto.ArtworkTitle);
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f5f5f5; margin: 0; padding: 0; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: #dc3545; color: white; padding: 30px; text-align: center; }}
                        .content {{ padding: 30px; }}
                        .outbid-box {{ background: #f8d7da; border: 2px solid #dc3545; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                        .bid-amount {{ font-size: 20px; font-weight: bold; color: #dc3545; }}
                        .new-bid {{ font-size: 24px; font-weight: bold; color: #28a745; }}
                        .action-box {{ background: #d1ecf1; border-radius: 8px; padding: 20px; margin: 20px 0; text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>⚠️ You've Been Outbid!</h1>
                            <p>Someone placed a higher bid</p>
                        </div>
                        <div class='content'>
                            <p>Dear {dto.BidderName},</p>
                            
                            <div class='outbid-box'>
                                <h3>Auction Update: {dto.ArtworkTitle}</h3>
                                <p><strong>Your Previous Bid:</strong> <span class='bid-amount'>₹{dto.YourBid:F2}</span></p>
                                <p><strong>New Highest Bid:</strong> <span class='new-bid'>₹{dto.NewHighestBid:F2}</span></p>
                                <p><strong>New Bidder:</strong> {dto.NewBidderName}</p>
                                <p><strong>Bid Time:</strong> {dto.BidTime:yyyy-MM-dd HH:mm}</p>
                            </div>
                            
                            <div class='action-box'>
                                <h4>🎯 Want to bid again?</h4>
                                <p>Don't let this artwork slip away! You can place a higher bid to regain the lead.</p>
                                <p><strong>Minimum next bid:</strong> ₹{dto.NewHighestBid + 100:F2}</p>
                            </div>
                            
                            <p>The auction is still active, so you have time to place another bid if you're interested in this artwork.</p>
                            <p>Good luck!</p>
                            
                            <p>Best regards,<br>The ArtMart Team</p>
                        </div>
                    </div>
                </body>
                </html>";

            var emailDto = new EmailDto
            {
                To = dto.BidderEmail,
                Subject = subject,
                Body = body,
                IsHtml = true
            };

            return await SendEmailAsync(emailDto);
        }

        public async Task<BoolDto> SendPaymentInitiatedWithUpiEmailAsync(string email, string buyerName, string artworkTitle, decimal amount, string upiId, string invoiceNumber, string? invoicePdf)
        {
            var subject = $"Payment Required - {artworkTitle}";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f5f5f5; margin: 0; padding: 0; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: white; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: #007bff; color: white; padding: 30px; text-align: center; }}
                        .content {{ padding: 30px; }}
                        .payment-box {{ background: #e7f3ff; border: 2px solid #007bff; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                        .amount {{ font-size: 24px; font-weight: bold; color: #007bff; }}
                        .upi-info {{ background: #f8f9fa; border-radius: 8px; padding: 20px; margin: 20px 0; }}
                        .urgent {{ background: #fff3cd; border: 1px solid #ffeaa7; border-radius: 8px; padding: 15px; margin: 20px 0; }}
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
                            
                            <div class='payment-box'>
                                <h3>🎨 Artwork Purchase Details</h3>
                                <p><strong>Artwork:</strong> {artworkTitle}</p>
                                <p><strong>Amount to Pay:</strong> <span class='amount'>₹{amount:F2}</span></p>
                                <p><strong>Invoice Number:</strong> {invoiceNumber}</p>
                            </div>
                            
                            <div class='upi-info'>
                                <h4>💰 Payment Instructions</h4>
                                <p><strong>UPI ID:</strong> <code>{upiId}</code></p>
                                <p><strong>Amount:</strong> ₹{amount:F2}</p>
                                <p><strong>Reference:</strong> {invoiceNumber}</p>
                                
                                <h5>How to Pay:</h5>
                                <ol>
                                    <li>Open your UPI app (PhonePe, Google Pay, Paytm, etc.)</li>
                                    <li>Send ₹{amount:F2} to UPI ID: <strong>{upiId}</strong></li>
                                    <li>Add reference: <strong>{invoiceNumber}</strong></li>
                                    <li>Complete the payment</li>
                                    <li>Take a screenshot of the payment confirmation</li>
                                </ol>
                            </div>
                            
                            <div class='urgent'>
                                <h4>⏰ Important</h4>
                                <p>Please complete payment within 48 hours to secure your artwork purchase.</p>
                                <p>After payment, we'll send you a confirmation receipt.</p>
                            </div>
                            
                            <p>The invoice is attached to this email for your records.</p>
                            <p>If you have any questions, please contact our support team.</p>
                            
                            <p>Thank you for your purchase!</p>
                            <p>Best regards,<br>The ArtMart Team</p>
                        </div>
                    </div>
                </body>
                </html>";

            var attachments = new List<EmailAttachmentDto>();
            if (!string.IsNullOrEmpty(invoicePdf))
            {
                attachments.Add(new EmailAttachmentDto
                {
                    FileName = $"Invoice_{invoiceNumber}.pdf",
                    Content = Convert.FromBase64String(invoicePdf),
                    ContentType = EmailConstants.ContentTypes.Pdf
                });
            }

            var emailDto = new EmailDto
            {
                To = email,
                Subject = subject,
                Body = body,
                IsHtml = true,
                Attachments = attachments
            };

            return await SendEmailAsync(emailDto);
        }
    }
}