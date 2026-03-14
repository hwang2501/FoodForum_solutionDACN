using FoodForum_Web.Areas.Admin.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace FoodForum_Web.Models.Users
{
    public class ForgetPasswordModel : ValidInput
    {
        public string Email { get; set; }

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
            if (string.IsNullOrEmpty(Email))
            {
                return (false, "Chưa nhập email!");
            }
            if (Email.Length > 50)
            {
                return (false, "Email chỉ được nhập tối đa 50 ký tự!");
            }
            return (true, "");
        }
    }
}
