using ArtMart.Application.DTOs;

namespace ArtMart.Application.Services.Interfaces
{
    public interface IEmailService
    {
        Task<BoolDto> SendEmailAsync(EmailDto dto);
        Task<BoolDto> SendWelcomeEmailAsync(WelcomeEmailDto dto);
        Task<BoolDto> SendRegistrationCredentialsEmailAsync(RegistrationCredentialsEmailDto dto);
        Task<BoolDto> SendAuctionEndEmailAsync(AuctionEndEmailDto dto);
        Task<BoolDto> SendBidNotificationEmailAsync(BidNotificationEmailDto dto);
        Task<BoolDto> SendPaymentCompletedBuyerEmailAsync(PaymentCompletedBuyerEmailDto dto);
        Task<BoolDto> SendPaymentCompletedArtistEmailAsync(PaymentCompletedArtistEmailDto dto);
        Task<BoolDto> SendAuctionSubscriptionConfirmationAsync(string email, string bidderName, string artworkTitle, DateTime auctionStartTime);
        Task<BoolDto> SendAuctionLiveNotificationAsync(string email, string bidderName, string artworkTitle, Guid artworkId);
        Task<BoolDto> SendPaymentRequestEmailAsync(PaymentRequestEmailDto dto);
        Task<BoolDto> SendAuctionWinnerEmailAsync(AuctionWinnerEmailDto dto);
        Task<BoolDto> SendArtistSaleNotificationEmailAsync(ArtistSaleNotificationEmailDto dto);
        Task<BoolDto> SendOutbidNotificationEmailAsync(OutbidNotificationEmailDto dto);
        Task<BoolDto> SendPaymentInitiatedWithUpiEmailAsync(string email, string buyerName, string artworkTitle, decimal amount, string upiId, string invoiceNumber, string? invoicePdf);
    }
}