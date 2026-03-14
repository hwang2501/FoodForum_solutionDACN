using BusinessObject.Models;
using BusinessObject.Models.Enum;
using FoodForum_Web.Areas.Admin.Models;

namespace FoodForum_Web.Models.Discussions
{
    public class DiscussionModel : ValidInput
    {
        public long? DiscussionId { get; set; }
        public string Title { get; set; }

        public long TopicId { get; set; }

        public string Content { get; set; }

        public Discussion? Discussion { get; set; }

        public (bool, string) IsCreateModelValid()
        {
            if (string.IsNullOrEmpty(Title))
            {
                return (false, "Chưa nhập tiêu đề!");
            }
            if (Title.Length > 200)
            {
                return (false, "Tiêu đề không được quá 50 ký tự!");
            }
            if(TopicId < 0)
            {
                return (false, "Chưa chọn chủ đề!");
            }
            if(string.IsNullOrEmpty(Content))
            {
                return (false, "Chưa nhập nội dung!");
            }
            return (true, "");
        }

        public (bool, string) IsUpdateModelValid()
        {
            if(DiscussionId == null)
            {
                return (false, "Không tìm thấy bài viết!");
            }
            if (string.IsNullOrEmpty(Title))
            {
                return (false, "Chưa nhập tiêu đề!");
            }
            if (Title.Length > 200)
            {
                return (false, "Tiêu đề không được quá 50 ký tự!");
            }
            if (TopicId < 0)
            {
                return (false, "Chưa chọn chủ đề!");
            }
            if (string.IsNullOrEmpty(Content))
            {
                return (false, "Chưa nhập nội dung!");
            }
            return (true, "");
        }

        public (bool, string) IsValid()
        {
            throw new NotImplementedException();
        }
    }
}
