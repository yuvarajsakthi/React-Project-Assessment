using ArtMart.Domain.Entities;

namespace ArtMart.Infrastructure.Repositories.Interfaces
{
    public interface ITransactionRepository : IArtMartRepository<Transaction>
    {
        Task<Transaction?> GetArtworkTransactionAsync(Guid artworkId);
        Task<IEnumerable<Transaction>> GetUserSalesAsync(Guid userId);
        Task<IEnumerable<Transaction>> GetUserPurchasesAsync(Guid userId);
        Task<Transaction?> GetByInvoiceNumberAsync(string invoiceNumber);
        Task<IEnumerable<Transaction>> GetCompletedTransactionsAsync();
        Task<Transaction?> GetByPaymentOrderIdAsync(string paymentOrderId);
    }
}