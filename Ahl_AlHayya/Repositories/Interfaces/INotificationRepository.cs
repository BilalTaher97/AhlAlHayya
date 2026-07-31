using Ahl_AlHayya.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<List<Notification>> GetUserNotificationsAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> MarkAllAsReadAsync(int userId);
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
    }
}
