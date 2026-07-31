using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Models
{
    public class NotificationListViewModel
    {
        public List<NotificationItemViewModel> Notifications { get; set; } = new();
        public int UnreadCount { get; set; }
    }

    public class NotificationItemViewModel
    {
        public int NotificationId { get; set; }
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgoText { get; set; } = null!;
        public string IconClass { get; set; } = null!;
    }
}
