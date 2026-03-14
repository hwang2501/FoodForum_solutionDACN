namespace FoodForum_Web.Areas.Admin.Models.RecipeTypes
{
    public class RecipeTypeModel : ValidInput
    {
        public long? RecipeTypeId { get; set; }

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
            if(RecipeTypeId == null)
            {
                return (false, "Không tìm thấy chuyên mục nấu ăn!");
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
