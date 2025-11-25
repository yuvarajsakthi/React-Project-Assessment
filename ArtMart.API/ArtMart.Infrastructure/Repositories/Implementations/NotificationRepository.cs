using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtMart.Infrastructure.Repositories.Implementations
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ArtMartDbContext _context;

        public NotificationRepository(ArtMartDbContext context)
        {
            _context = context;
        }

        public async Task<Notification> CreateAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(Guid userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();
        }

        public async Task<Notification?> GetByIdAsync(int id)
        {
            return await _context.Notifications.FindAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return false;
            
            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}