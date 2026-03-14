using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObject.Models.Enum;

namespace BusinessObject.Models
{
    public class Discussion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DiscussionId { get; set; }

        [ForeignKey(nameof(Topic))]
        public long TopicId { get; set; }
        [ForeignKey(nameof(User))]
        public long UserId { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string Title { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string Content { get; set; }
        public int ViewCount { get; set; } = 0;

        public int CommentCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public CensorshipStatus Status { get; set; }

        public PriorityLevel? PriorityLevel { get; set; }

        public DiscussionTopic Topic { get; set; }

        public User User { get; set; }

        public List<Comment>? Comments { get; set; }
    }
}
