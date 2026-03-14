using BusinessObject.Models.Enum;

namespace FoodForum_Web.Models.Notifications
{
    public class NotificationModel
    {
        public long NotiEventId { get; set; }

        public long UserNotiId { get; set; }

        public NotificationType Type { get; set; }

        public long ActorId { get; set; }

        public NotificationTarget Target { get; set; }

        public long TargetId { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; }

        public string SelectedUrl { get; set; }

        public string Message { get; set; }

        public string IconDiv { get; set; }
    }
}
