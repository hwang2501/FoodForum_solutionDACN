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
    public class Comment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CommentId { get; set; }
        [ForeignKey(nameof(Recipe))]
        public long? RecipeId { get; set; }
        [ForeignKey(nameof(Discussion))]
        public long? DiscussionId { get; set; }
        [ForeignKey(nameof(User))]
        public long UserId { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public CensorshipStatus Status { get; set; }

        public Recipe? Recipe { get; set; }

        public Discussion? Discussion { get; set; }

        public User User { get; set; }
    }
}
