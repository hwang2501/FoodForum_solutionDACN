using FoodForum_Web.Areas.Admin.Models.Users;
using FoodForum_Web.Models.Discussions;
using FoodForum_Web.Models.Recipes;

namespace FoodForum_Web.Areas.Admin.Models.Home
{
    public class DashboardModel
    {
        public int TotalUsers { get; set; }
        public int TotalDiscussions { get; set; }
        public int TotalRecipes { get; set; }
        public int TotalActiveUsers { get; set; }
        public int TotalInactiveUsers { get; set; }

        public int TotalCommentsNotApproved { get; set; }

        public int TotalEvaluatesNotApproved { get; set; }

        public int TotalDiscussionsNotApproved { get; set; }

        public int TotalRecipesNotApproved { get; set; }

        public List<UserModel> NewUsersThisMonth { get; set; }

        public List<int> TotalDiscussionThisYear { get; set; }

        public List<int> TotalDiscussionApprovedThisYear { get; set; }

        public List<int> TotalDiscussionDenyThisYear { get; set; }

        public List<int> TotalDiscussionPendingThisYear { get; set; }

        public List<int> TotalRecipeThisYear { get; set; }

        public List<int> TotalRecipeApprovedThisYear { get; set; }

        public List<int> TotalRecipeDenyThisYear { get; set; }

        public List<int> TotalRecipePendingThisYear { get; set; }
    }
}
