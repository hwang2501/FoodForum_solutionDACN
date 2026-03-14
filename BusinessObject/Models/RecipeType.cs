using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class RecipeType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RecipeTypeId { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string Title { get; set; }

        public bool IsActive { get; set; }

        public List<Recipe>? Recipes { get; set; }
    }
}
