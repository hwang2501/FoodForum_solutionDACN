using BusinessObject.Models;
using FoodForum_Web.Areas.Admin.Models;

namespace FoodForum_Web.Models.Discussions
{
    public class DiscussionPageModel
    {
        public PagingViewModel<Discussion> PagingViewModel { get; set; }

        public DiscussionTopic Topic { get; set; }

    }
}
