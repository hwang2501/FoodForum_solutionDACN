using BusinessObject.Models.Enum;

namespace FoodForum_Web.Models.Notifications
{
    public class NotificationPageModel
    {
        public List<NotificationModel> List { get; set; }

        public int TotalCount { get; set; }

        public int TotalNotReadCount { get; set; }

        public int NewCount { get; set; }

        public int? PageSize { get; set; }

        public int? Filter { get; set; } = 0;

        public bool IsShowDropDown { get; set; } = true;
    }
}
