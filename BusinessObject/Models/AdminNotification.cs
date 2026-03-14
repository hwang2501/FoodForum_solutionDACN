using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class AdminNotification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long AdminNotiId { get; set; }

        [ForeignKey(nameof(Notification))]

        public long NotiEventId { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        public NotificationEvent Notification { get; set; }
    }
}
