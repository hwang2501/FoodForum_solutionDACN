using FoodForum_Web.Areas.Admin.Models;

namespace FoodForum_Web.Models.Users
{
    public class LoginModel : ValidInput
    {
        public string UsernameOrEmail { get; set; }

        public string Password { get; set; }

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
            if (string.IsNullOrEmpty(UsernameOrEmail))
            {
                return (false, "Chưa nhập tên tài khoản hoặc email!");
            }
            if (UsernameOrEmail.Length > 50)
            {
                return (false, "Tên tài khoản hoặc email không được quá 50 ký tự!");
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
    }
}
