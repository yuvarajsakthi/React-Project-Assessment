using ArtMart.Domain.Entities;

namespace ArtMart.Infrastructure.Repositories.Interfaces
{
    public interface IArtworkRepository : IArtMartRepository<Artwork>
    {
        Task<IEnumerable<Artwork>> GetEndedAuctionsForNotificationAsync();
        Task<bool> MarkWinnerNotifiedAsync(Guid artworkId);
        Task<IEnumerable<Artwork>> GetActiveArtworksAsync();
        Task<IEnumerable<Artwork>> GetUpcomingArtworksAsync();
        Task<IEnumerable<Artwork>> GetCompletedArtworksAsync();
        Task<Artwork?> GetArtworkWithBidsAsync(Guid artworkId);
        Task<IEnumerable<Artwork>> GetArtistArtworksAsync(Guid artistId);

        Task<bool> MarkAuctionCompletedAsync(Guid artworkId);
    }
}