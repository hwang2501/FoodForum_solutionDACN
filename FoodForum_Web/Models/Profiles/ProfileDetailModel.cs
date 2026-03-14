using BusinessObject.Models;

namespace FoodForum_Web.Models.Profiles
{
    public class ProfileDetailModel
    {
        public List<Discussion> Discussions { get; set; }

        public List<Recipe> Recipes { get; set; }

        public User User { get; set; }

        public List<Favorite> Favorites { get; set; }

        public int TotalFollowers { get; set; } = 0;

        public int TotalDiscussions { get; set; } = 0;
        public int TotalRecipes { get; set; } = 0;

        public int DiscussionShow { get; set; } = 3;

        public bool IsFollowing { get; set; } = false;
    }
}
