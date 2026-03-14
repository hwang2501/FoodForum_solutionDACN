using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObject.Models
{
    public class UserNotification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long UserNotiId { get; set; }

        [ForeignKey(nameof(User))]
        public long UserId { get; set; }

        [ForeignKey(nameof(Notification))]        
        
        public long NotiEventId { get; set; }

        public bool IsRead { get; set; }

        public User User { get; set; }

        public NotificationEvent Notification { get; set; }
    }
}
