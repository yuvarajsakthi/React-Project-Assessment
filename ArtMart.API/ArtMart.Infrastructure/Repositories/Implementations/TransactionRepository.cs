using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtMart.Infrastructure.Repositories.Implementations
{
    public class TransactionRepository : ArtMartRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ArtMartDbContext context) : base(context) 
        {
        }

        public async Task<Transaction?> GetArtworkTransactionAsync(Guid artworkId) =>
            await _context.Transactions
                .Include(t => t.Artwork)
                .Include(t => t.Buyer)
                .FirstOrDefaultAsync(t => t.ArtworkId == artworkId);

        public async Task<IEnumerable<Transaction>> GetUserSalesAsync(Guid userId) =>
            await _context.Transactions
                .Include(t => t.Artwork)
                .Include(t => t.Buyer)
                .Where(t => t.Artwork.ArtistId == userId)
                .ToListAsync();

        public async Task<IEnumerable<Transaction>> GetUserPurchasesAsync(Guid userId) =>
            await _context.Transactions
                .Include(t => t.Artwork)
                .Include(t => t.Buyer)
                .Where(t => t.BuyerId == userId)
                .ToListAsync();

        public async Task<Transaction?> GetByInvoiceNumberAsync(string invoiceNumber) =>
            await _context.Transactions
                .Include(t => t.Artwork)
                .Include(t => t.Buyer)
                .FirstOrDefaultAsync(t => t.InvoiceNumber == invoiceNumber);

        public async Task<IEnumerable<Transaction>> GetCompletedTransactionsAsync() =>
            await _context.Transactions
                .Include(t => t.Artwork)
                .Include(t => t.Buyer)
                .Where(t => t.IsPaymentConfirmed)
                .ToListAsync();

        public async Task<Transaction?> GetByPaymentOrderIdAsync(string paymentOrderId) =>
            await _context.Set<Transaction>().FirstOrDefaultAsync(t => t.PaymentOrderId == paymentOrderId);
    }
}