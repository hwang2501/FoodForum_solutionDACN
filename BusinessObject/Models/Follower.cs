using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class Follower
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long FollowerId { get; set; }

        [ForeignKey(nameof(User))]
        public long UserId { get; set; }

        [ForeignKey(nameof(FollowingUser))]
        public long FollowingUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public User User { get; set; }
        public User FollowingUser { get; set; }
    }
}
