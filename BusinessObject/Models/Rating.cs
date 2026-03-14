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
    public class Rating
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RatingId { get; set; }

        [ForeignKey(nameof(Recipe))]
        public long RecipeId { get; set; }
        [ForeignKey(nameof(User))]
        public long UserId { get; set; }
        public RatingScore Score { get; set; }

        [ForeignKey(nameof(Comment))]
        public long CommentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Recipe Recipe { get; set; }

        public User User { get; set; }

        public Comment Comment { get; set; }
    }
}
