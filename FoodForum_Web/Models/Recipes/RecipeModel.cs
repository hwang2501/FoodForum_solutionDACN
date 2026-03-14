using BusinessObject.Models;
using BusinessObject.Models.Enum;
using FoodForum_Web.Areas.Admin.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodForum_Web.Models.Recipes
{
    public class RecipeModel : ValidInput
    {
        public long? RecipeId { get; set; }
        public string Title { get; set; }

        public long RecipeTypeId { get; set; }

        public string Description { get; set; }

        public string Instructions { get; set; }

        public string Ingredients { get; set; }
        public IFormFile[]? ImageUrl { get; set; }

        public int BannerIndex { get; set; } = 0;

        public int CookingMinutes { get; set; } = 0;

        public int PreparationMinutes { get; set; } = 0;

        public int Servings { get; set; } = 0;

        public string? VideoUrl { get; set; }

        public CookingDifficulty Difficulty { get; set; }

        public List<GalleryRecipe>? Galleries { get; set; }

        public (bool, string) IsCreateModelValid()
        {
            if(string.IsNullOrEmpty(Title))
            {
                return (false, "Chưa nhập tiêu đề!");
            }
            if (Title.Length > 200)
            {
                return (false, "Tiêu đề không được quá 200 ký tự!");
            }
            if (RecipeTypeId < 0)
            {
                return (false, "Chưa chọn chuyên mục nấu ăn!");
            }
            if (string.IsNullOrEmpty(Description))
            {
                return (false, "Chưa nhập mô tả!");
            }
            if(Description.Length > 500)
            {
                return (false, "Mô tả không được quá 500 ký tự!");
            }
            if (string.IsNullOrEmpty(Instructions))
            {
                return (false, "Chưa nhập hướng dẫn!");
            }
            if (Instructions.Length > 4000)
            {
                return (false, "Hướng dẫn không được quá 4000 ký tự!");
            }
            if (string.IsNullOrEmpty(Ingredients))
            {
                return (false, "Chưa nhập nguyên liệu!");
            }
            if (Ingredients.Length > 4000)
            {
                return (false, "Nguyên liệu không được quá 4000 ký tự!");
            }
            if(ImageUrl == null || ImageUrl.Length == 0)
            {
                return (false, "Chưa chọn ảnh!");
            }
            if (VideoUrl != null)
            {
                if (!VideoUrl.Contains("www.youtube.com/watch?v=")
                    && !VideoUrl.Contains("https://www.youtube.com/watch?v=")
                    && !VideoUrl.Contains("https://youtu.be/"))
                {
                    return (false, $"Không nhập đúng định dạng youtube video!\n (https://www.youtube.com/watch, https://youtu.be/)");
                }
            }
            if (CookingMinutes < 0)
            {
                return (false, "Thời gian nấu không hợp lệ!");
            }
            if (PreparationMinutes < 0)
            {
                return (false, "Thời gian chuẩn bị không hợp lệ!");
            }
            if (Servings < 0)
            {
                return (false, "Số lượng phục vụ không hợp lệ!");
            }
            return (true, "");
        }

        public (bool, string) IsUpdateModelValid()
        {
            if(RecipeId == null)
            {
                return (false, "Không tìm thấy công thức!");
            }
            if (string.IsNullOrEmpty(Title))
            {
                return (false, "Chưa nhập tiêu đề!");
            }
            if (Title.Length > 200)
            {
                return (false, "Tiêu đề không được quá 200 ký tự!");
            }
            if (RecipeTypeId < 0)
            {
                return (false, "Chưa chọn chuyên mục nấu ăn!");
            }
            if (string.IsNullOrEmpty(Description))
            {
                return (false, "Chưa nhập mô tả!");
            }
            if (Description.Length > 500)
            {
                return (false, "Mô tả không được quá 500 ký tự!");
            }
            if (string.IsNullOrEmpty(Instructions))
            {
                return (false, "Chưa nhập hướng dẫn!");
            }
            if (Instructions.Length > 4000)
            {
                return (false, "Hướng dẫn không được quá 4000 ký tự!");
            }
            if (string.IsNullOrEmpty(Ingredients))
            {
                return (false, "Chưa nhập nguyên liệu!");
            }
            if (Ingredients.Length > 4000)
            {
                return (false, "Nguyên liệu không được quá 4000 ký tự!");
            }
            if (ImageUrl == null || ImageUrl.Length == 0)
            {
                return (false, "Chưa chọn ảnh!");
            }
            if (VideoUrl != null)
            {
                if (!VideoUrl.Contains("www.youtube.com/watch?v=")
                && !VideoUrl.Contains("https://www.youtube.com/watch?v=")
                && !VideoUrl.Contains("https://youtu.be/"))
                {
                    return (false, $"Không nhập đúng định dạng youtube video!\n (https://www.youtube.com/watch, https://youtu.be/)");
                }
            }
            if (CookingMinutes < 0)
            {
                return (false, "Thời gian nấu không hợp lệ!");
            }
            if (PreparationMinutes < 0)
            {
                return (false, "Thời gian chuẩn bị không hợp lệ!");
            }
            if (Servings < 0)
            {
                return (false, "Số lượng phục vụ không hợp lệ!");
            }
            return (true, "");
        }

        public (bool, string) IsValid()
        {
            throw new NotImplementedException();
        }
    }
}
