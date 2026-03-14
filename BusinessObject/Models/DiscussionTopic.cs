using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class DiscussionTopic
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TopicId { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string Title { get; set; }

        public int TotalDiscussions { get; set; } = 0;

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Discussion>? Discussions { get; set; }
    }
}
