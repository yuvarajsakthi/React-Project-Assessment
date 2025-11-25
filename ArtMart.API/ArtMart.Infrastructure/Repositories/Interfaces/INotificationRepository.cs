using ArtMart.Domain.Entities;

namespace ArtMart.Infrastructure.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<Notification> CreateAsync(Notification notification);
        Task<List<Notification>> GetUserNotificationsAsync(Guid userId);
        Task<Notification?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}