using FoodForum_Web.Areas.Admin.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodForum_Web.Models.Users
{
    public class ProfileModel : ValidInput
    {
        public long UserId { get; set; }
        public string Username { get; set; }
        public string Fullname { get; set; }

        public string Email { get; set; }

        public string? NewPassword { get; set; }

        public IFormFile? AvatarUrl { get; set; }

        public string? AvatarUrlString { get; set; }
        public string Bio { get; set; }

        public (bool, string) IsCreateModelValid()
        {
            throw new NotImplementedException();
        }

        public (bool, string) IsUpdateModelValid()
        {
            throw new NotImplementedException();
        }

        public (bool, string) IsValid()
        {
            if(string.IsNullOrEmpty(Username))
            {
                return (false, "Chưa nhập tên đăng nhập!");
            }
            if(Username.Length > 50)
            {
                return (false, "Tên đăng nhập chỉ được nhập tối đa 50 ký tự!");
            }
            if (string.IsNullOrEmpty(Fullname))
            {
                return (false, "Chưa nhập họ tên!");
            }
            if (Fullname.Length > 50)
            {
                return (false, "Họ và tên chỉ được nhập tối đa 50 ký tự!");
            }
            if (string.IsNullOrEmpty(Email))
            {
                return (false, "Chưa nhập email!");
            }
            if (Email.Length > 50)
            {
                return (false, "Email chỉ được nhập tối đa 50 ký tự!");
            }
            if (NewPassword != null)
            {
                if(NewPassword.Length <= 0)
                {
                    return (false, "Chưa nhập mật khẩu!");
                }
            }
            if (string.IsNullOrEmpty(Bio))
            {
                return (false, "Chưa nhập giới thiệu!");
            }
            if(Bio.Length > 500)
            {
                return (false, "Tiểu sử chỉ được nhập tối đa 500 ký tự!");
            }
            return (true, "");
        }
    }
}
