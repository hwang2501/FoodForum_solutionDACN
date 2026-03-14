using BusinessObject.Models;

namespace FoodForum_Web.Models.Recipes
{
    public class RecipeDetailModel
    {
        public Recipe Recipe { get; set; }

        public bool IsFavorite { get; set; }
    }
}
