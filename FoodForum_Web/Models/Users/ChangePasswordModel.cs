using FoodForum_Web.Areas.Admin.Models;
using Microsoft.IdentityModel.Tokens;

namespace FoodForum_Web.Models.Users
{
    public class ChangePasswordModel : ValidInput
    {
        public long UserId { get; set; }
        public string newPassword { get; set; }

        public string verifyPassword { get; set; }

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
            if (string.IsNullOrEmpty(newPassword))
            {
                return (false, "Chưa nhập mật khẩu!");
            }
            if (newPassword.Length > 50)
            {
                return (false, "Mật khẩu không được quá 50 ký tự!");
            }
            if (string.IsNullOrEmpty(verifyPassword))
            {
                return (false, "Chưa nhập xác nhận mật khẩu!");
            }
            if(verifyPassword != newPassword)
            {
                return (false, "Xác nhận mật khẩu chưa đúng!");
            }
            return (true, "");
        }
    }
}
