using BusinessObject.Models;

namespace FoodForum_Web.Models.Home
{
    public class IndexPageModel
    {
        public IEnumerable<DiscussionTopic> Topics { get; set; }

        public IEnumerable<User> FollowingUsers { get; set; }

        public IEnumerable<User> Users { get; set; }

        public int TotalUsers { get; set; }
    }
}
