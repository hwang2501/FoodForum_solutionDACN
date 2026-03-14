using BusinessObject.Models.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodForum_Web.Areas.Admin.Models.Users
{
    public class UserModel : ValidInput
    {
        public long? UserId { get; set; }
        public string Username { get; set; }
        public string Fullname { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }

        public IFormFile? AvatarUrl { get; set; }

        public string? Avatar { get; set; }
        public string Bio { get; set; }
        public Role Role { get; set; }

        public (bool, string) IsCreateModelValid()
        {
            if (string.IsNullOrEmpty(Username))
            {
                return (false, "Chưa nhập tên tài khoản!");
            }
            if(Username.Length > 50)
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
            if (string.IsNullOrEmpty(Bio))
            {
                return (false, "Chưa nhập tiểu sử!");
            }
            if (Bio.Length > 500)
            {
                return (false, "Tiểu sử không được quá 500 ký tự!");
            }
            if (Role != Role.Admin && Role != Role.User)
            {
                return (false, "Chưa chọn vai trò!");
            }
            return (true, "");
        }

        public (bool, string) IsUpdateModelValid()
        {
            if (UserId == null)
            {
                return (false, "Không tìm thấy mã người dùng!");
            }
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
            if (string.IsNullOrEmpty(Bio))
            {
                return (false, "Chưa nhập tiểu sử!");
            }
            if (Bio.Length > 500)
            {
                return (false, "Tiểu sử không được quá 500 ký tự!");
            }
            if (Role != Role.Admin && Role != Role.User)
            {
                return (false, "Chưa chọn vai trò!");
            }
            return (true, "");
        }

        public (bool, string) IsValid()
        {
            throw new NotImplementedException();
        }
    }
}
