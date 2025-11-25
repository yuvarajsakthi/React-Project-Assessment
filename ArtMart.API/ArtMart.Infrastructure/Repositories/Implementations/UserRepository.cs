using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtMart.Infrastructure.Repositories.Implementations
{
    public class UserRepository : ArtMartRepository<User>, IUserRepository
    {
        public UserRepository(ArtMartDbContext context) : base(context) 
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> IsGalleryNameUniqueAsync(string galleryName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(galleryName);
            return !await _dbSet.AsNoTracking().AnyAsync(u => u.GalleryName == galleryName);
        }

        public async Task<bool> IsPhoneNumberUniqueAsync(string phoneNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
            return !await _dbSet.AsNoTracking().AnyAsync(u => u.PhoneNumber == phoneNumber);
        }

        public async Task<bool> IsUpiIdUniqueAsync(string upiId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(upiId);
            return !await _dbSet.AsNoTracking().AnyAsync(u => u.UpiId == upiId);
        }

        public async Task<List<User>> GetAllArtistsAsync() =>
            await _dbSet.AsNoTracking()
                .Where(u => u.Role == ArtMart.Domain.Enums.UserRole.Artist)
                .ToListAsync();
    }
}