using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class GalleryRecipe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long GalleryRecipeId { get; set; }

        [ForeignKey(nameof(Recipe))]
        public long RecipeId { get; set; }
        [Column(TypeName = "varchar(500)")]
        public string ImageUrl { get; set; }

        public Recipe Recipe { get; set; }
    }
}
