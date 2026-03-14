namespace FoodForum_Web.Areas.Admin.Models.Topics
{
    public class TopicModel : ValidInput
    {
        public long? TopicId { get; set; }

        public string Title { get; set; }

        public (bool, string) IsCreateModelValid()
        {
            if(string.IsNullOrEmpty(Title))
            {
                return (false, "Chưa nhập tiêu đề!");
            }
            return (true, "");
        }

        public (bool, string) IsUpdateModelValid()
        {
            if(TopicId == null)
            {
                return (false, "Không tìm thấy chủ đề!");
            }
            if (string.IsNullOrEmpty(Title))
            {
                return (false, "Chưa nhập tiêu đề!");
            }
            return (true, "");
        }

        public (bool, string) IsValid()
        {
            throw new NotImplementedException();
        }
    }
}
