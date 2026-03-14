using BusinessObject.Models;

namespace FoodForum_Web.Models.Recipes
{
    public class IndexViewModel
    {
        public IEnumerable<RecipeType> List;

        public IEnumerable<RecipeType> RecipeTypes;
        public string? search { get; set; }

        public long[]? types { get; set; }

        public int? difficulty { get; set; }

        public int? cookingTime { get; set; }

        public int? prepareTime { get; set; }

        public int? cookingTimeFrom { get; set; }

        public int? cookingTimeTo { get; set; }

        public int? prepareTimeFrom { get; set; }

        public int? prepareTimeTo { get; set; }
    }
}
