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
    public class Recipe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RecipeId { get; set; }

        [ForeignKey(nameof(User))]
        public long UserId { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string Title { get; set; }

        [ForeignKey(nameof(RecipeType))]
        public long RecipeTypeId { get; set; }

        [Column(TypeName = "nvarchar(500)")]
        public string Description { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string Instructions { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string Ingredients { get; set; }
        [Column(TypeName = "varchar(500)")]
        public string ImageUrl { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? VideoUrl { get; set; }

        public int CommentCount { get; set; } = 0;

        public int CookingMinutes { get; set; } = 0;

        public int PreparationMinutes { get; set; } = 0;

        public int Servings { get; set; } = 0;

        public CookingDifficulty Difficulty { get; set; }
        public double AverageRating { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public CensorshipStatus Status { get; set; }

        public RecipeType RecipeType { get; set; }

        public User User { get; set; }

        public List<Rating>? Ratings { get; set; }

        public List<Comment>? Comments { get; set; }

        public List<Favorite>? Favorites { get; set; }

        public List<GalleryRecipe>? Galleries { get; set; }
    }
}
