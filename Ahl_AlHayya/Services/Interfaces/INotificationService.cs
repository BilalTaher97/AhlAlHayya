using Ahl_AlHayya.Models;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface INotificationService
    {
        Task<NotificationListViewModel> GetNotificationsAsync(int userId);
        Task<bool> MarkAllAsReadAsync(int userId);
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
    }
}
