using BusinessObject.Models.Enum;
using FoodForum_Web.Areas.Admin.Models;

namespace FoodForum_Web.Models.Users
{
    public class RegisterModel : ValidInput
    {
        public string Username { get; set; }

        public string Fullname { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public IFormFile? AvatarUrl { get; set; }

        public (bool, string) IsCreateModelValid()
        {
            if (string.IsNullOrEmpty(Username))
            {
                return (false, "Chưa nhập tên tài khoản!");
            }
            if (Username.Length > 50)
            {
                return (false, "Tên tài khoản không được quá 50 ký tự!");
            }
            if (string.IsNullOrEmpty(Fullname))
            {
                return (false, "Chưa nhập họ tên!");
            }
            if (Fullname.Length > 50)
            {
                return (false, "Họ tên không được quá 50 ký tự!");
            }
            if (string.IsNullOrEmpty(Email))
            {
                return (false, "Chưa nhập email!");
            }
            if (Email.Length > 50)
            {
                return (false, "Email không được quá 50 ký tự!");
            }
            if (string.IsNullOrEmpty(Password))
            {
                return (false, "Chưa nhập mật khẩu!");
            }
            if (Password.Length > 50)
            {
                return (false, "Mật khẩu không được quá 50 ký tự!");
            }
            return (true, "");
        }

        public (bool, string) IsUpdateModelValid()
        {
            throw new NotImplementedException();
        }

        public (bool, string) IsValid()
        {
            throw new NotImplementedException();
        }
    }
}
