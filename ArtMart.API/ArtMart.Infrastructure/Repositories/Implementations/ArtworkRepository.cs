using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtMart.Infrastructure.Repositories.Implementations
{
    public class ArtworkRepository : ArtMartRepository<Artwork>, IArtworkRepository
    {
        public ArtworkRepository(ArtMartDbContext context) : base(context) 
        {
        }

        public async Task<IEnumerable<Artwork>> GetEndedAuctionsForNotificationAsync() =>
            await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Winner)
                .Where(a => a.AuctionEndTime <= DateTime.UtcNow && a.IsActive && !a.WinnerNotified)
                .ToListAsync();

        public async Task<bool> MarkWinnerNotifiedAsync(Guid artworkId)
        {
            var artwork = await _context.Artworks.FindAsync(artworkId);
            if (artwork != null)
            {
                artwork.WinnerNotified = true;
                await _context.SaveChangesAsync();
            }
            return true;
        }

        public async Task<IEnumerable<Artwork>> GetActiveArtworksAsync() =>
            await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Winner)
                .Where(a => a.Status == ArtMart.Domain.Enums.AuctionStatus.Live)
                .ToListAsync();

        public async Task<IEnumerable<Artwork>> GetUpcomingArtworksAsync() =>
            await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Winner)
                .Where(a => a.Status == ArtMart.Domain.Enums.AuctionStatus.Upcoming)
                .ToListAsync();

        public async Task<IEnumerable<Artwork>> GetCompletedArtworksAsync() =>
            await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Winner)
                .Where(a => a.Status == ArtMart.Domain.Enums.AuctionStatus.Ended || a.Status == ArtMart.Domain.Enums.AuctionStatus.Completed)
                .ToListAsync();

        public async Task<Artwork?> GetArtworkWithBidsAsync(Guid artworkId) =>
            await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Winner)
                .Include(a => a.Bids)
                .FirstOrDefaultAsync(a => a.ArtworkId == artworkId);

        public async Task<IEnumerable<Artwork>> GetArtistArtworksAsync(Guid artistId) =>
            await _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Winner)
                .Where(a => a.ArtistId == artistId)
                .ToListAsync();



        public async Task<bool> MarkAuctionCompletedAsync(Guid artworkId)
        {
            var artwork = await _context.Artworks.FindAsync(artworkId);
            if (artwork != null)
            {
                artwork.Status = ArtMart.Domain.Enums.AuctionStatus.Completed;
                artwork.IsActive = false;
                await _context.SaveChangesAsync();
            }
            return true;
        }
    }
}