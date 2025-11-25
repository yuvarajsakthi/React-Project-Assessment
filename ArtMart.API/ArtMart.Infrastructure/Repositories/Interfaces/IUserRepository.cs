using ArtMart.Domain.Entities;

namespace ArtMart.Infrastructure.Repositories.Interfaces
{
    public interface IUserRepository : IArtMartRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> IsGalleryNameUniqueAsync(string galleryName);
        Task<bool> IsPhoneNumberUniqueAsync(string phoneNumber);
        Task<bool> IsUpiIdUniqueAsync(string upiId);
        Task<List<User>> GetAllArtistsAsync();
    }
}