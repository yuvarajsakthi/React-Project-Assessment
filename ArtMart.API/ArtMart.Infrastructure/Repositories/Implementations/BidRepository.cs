using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtMart.Infrastructure.Repositories.Implementations
{
    public class BidRepository : ArtMartRepository<Bid>, IBidRepository
    {
        public BidRepository(ArtMartDbContext context) : base(context) 
        {
        }

        public async Task<Bid?> GetHighestBidAsync(Guid artworkId) =>
            await _context.Bids
                .Where(b => b.ArtworkId == artworkId)
                .OrderByDescending(b => b.BidAmount)
                .FirstOrDefaultAsync();

        public async Task<List<Bid>> GetUserBidsWithArtworkAsync(Guid userId)
        {
            return await _context.Set<Bid>()
                .Include(b => b.Artwork)
                .Include(b => b.Bidder)
                .Where(b => b.BidderId == userId)
                .OrderByDescending(b => b.BidTime)
                .ToListAsync();
        }
    }
}