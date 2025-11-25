using ArtMart.Domain.Entities;

namespace ArtMart.Infrastructure.Repositories.Interfaces
{
    public interface IBidRepository : IArtMartRepository<Bid>
    {
        Task<Bid?> GetHighestBidAsync(Guid artworkId);
        Task<List<Bid>> GetUserBidsWithArtworkAsync(Guid userId);
    }
}