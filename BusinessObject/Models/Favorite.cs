using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class Favorite
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long FavoriteId { get; set; }

        [ForeignKey(nameof(Recipe))]
        public long RecipeId { get; set; }


        [ForeignKey(nameof(User))]
        public long UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Recipe Recipe { get; set; }

        public User User { get; set; }
    }
}
