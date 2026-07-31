using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<NotificationListViewModel> GetNotificationsAsync(int userId)
        {
            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId);
            var unreadCount = await _notificationRepository.GetUnreadCountAsync(userId);

            var items = notifications.Select(n => new NotificationItemViewModel
            {
                NotificationId = n.NotificationId,
                Title = n.Title ?? "إشعار جديد",
                Message = n.Message ?? string.Empty,
                IsRead = n.IsRead ?? false,
                CreatedAt = n.CreatedAt ?? DateTime.UtcNow,
                TimeAgoText = GetArabicTimeAgo(n.CreatedAt ?? DateTime.UtcNow),
                IconClass = GetIconForNotification(n.Title, n.Message)
            }).ToList();

            // Load fallback mock notifications for demo if list is empty
            if (!items.Any())
            {
                items.Add(new NotificationItemViewModel
                {
                    NotificationId = -1,
                    Title = "تمت الموافقة على طلب شحن الرصيد",
                    Message = "لقد تمت الموافقة على طلب الشحن بقيمة 10.00 JOD عبر CliQ بنجاح.",
                    IsRead = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    TimeAgoText = "منذ يومين",
                    IconClass = "fas fa-wallet"
                });

                items.Add(new NotificationItemViewModel
                {
                    NotificationId = -2,
                    Title = "مرحباً بك في أهل الهية",
                    Message = "تم إنشاء حسابك بنجاح. يرجى إكمال رفع الوثائق لتفعيل الحساب بالكامل.",
                    IsRead = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    TimeAgoText = "منذ 3 أيام",
                    IconClass = "fas fa-user-check"
                });

                unreadCount = 0; // fallbacks are marked as read in the demo
            }

            return new NotificationListViewModel
            {
                Notifications = items,
                UnreadCount = unreadCount
            };
        }

        public async Task<bool> MarkAllAsReadAsync(int userId)
        {
            return await _notificationRepository.MarkAllAsReadAsync(userId);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int userId)
        {
            if (notificationId < 0) return true; // mock items
            return await _notificationRepository.MarkAsReadAsync(notificationId, userId);
        }

        private static string GetArabicTimeAgo(DateTime dateTime)
        {
            var diff = DateTime.UtcNow - dateTime;

            if (diff.TotalSeconds < 60)
                return "الآن";
            if (diff.TotalMinutes < 60)
            {
                int mins = (int)diff.TotalMinutes;
                if (mins == 1) return "منذ دقيقة";
                if (mins == 2) return "منذ دقيقتين";
                if (mins >= 3 && mins <= 10) return $"منذ {mins} دقائق";
                return $"منذ {mins} دقيقة";
            }
            if (diff.TotalHours < 24)
            {
                int hrs = (int)diff.TotalHours;
                if (hrs == 1) return "منذ ساعة";
                if (hrs == 2) return "منذ ساعتين";
                if (hrs >= 3 && hrs <= 10) return $"منذ {hrs} ساعات";
                return $"منذ {hrs} ساعة";
            }
            if (diff.TotalDays < 2)
                return "أمس";
            if (diff.TotalDays < 3)
                return "منذ يومين";
            
            int days = (int)diff.TotalDays;
            if (days >= 3 && days <= 10) return $"منذ {days} أيام";
            return $"منذ {days} يوم";
        }

        private static string GetIconForNotification(string? title, string? message)
        {
            var text = (title ?? string.Empty) + " " + (message ?? string.Empty);
            text = text.ToLower();

            if (text.Contains("شحن") || text.Contains("رصيد") || text.Contains("دفع") || text.Contains("سحب") || text.Contains("مال"))
                return "fas fa-wallet";
            if (text.Contains("مرحباً") || text.Contains("حساب") || text.Contains("وثائق") || text.Contains("تفعيل"))
                return "fas fa-user-check";
            if (text.Contains("سيارة") || text.Contains("مركبة"))
                return "fas fa-car";
            if (text.Contains("رحلة") || text.Contains("توصيل"))
                return "fas fa-route";

            return "fas fa-bell";
        }
    }
}
