using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Models.Notifications;
using FoodForum_Web.Services;
using FoodForum_Web.Utils;
using iText.Kernel.Geom;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace FoodForum_Web.ViewComponents
{
    public class NotificationsViewComponent : ViewComponent
    {
        private readonly NotificationService _notifService;
        public NotificationsViewComponent(NotificationService notifService)
        {
            _notifService = notifService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string? viewName = null, bool showDropDown = true, int? filter = 0, int? pageSize = 5)
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (string.IsNullOrEmpty(userJson))
            {
                return Content(string.Empty);
            }
            User? curUser = JsonSerializer.Deserialize<User>(userJson);
            if (curUser == null)
            {
                return Content(string.Empty);
            }
            var notifPageModel = await _notifService.GetNotifications(curUser, filter, pageSize);
            notifPageModel.IsShowDropDown = showDropDown;
            if (viewName != null)
            {
                return View(viewName, notifPageModel);
            }
            return View(notifPageModel);
        }
    }
}
