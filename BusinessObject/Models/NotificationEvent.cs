using BusinessObject.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class NotificationEvent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long NotiEventId { get; set; }

        public NotificationType Type { get; set; }

        public long ActorId { get; set; }

        public NotificationTarget Target { get; set; }

        public long TargetId { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<UserNotification>? UserNotify { get; set; }
    }
}
