using BusinessObject.Models.Enum;
using BusinessObject.Models;
using DataAccess.Repository;
using FoodForum_Web.Models.Notifications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;
using FoodForum_Web.Utils;
using System.Linq;
using System.Text.RegularExpressions;
using FoodForum_Web.Services;

namespace FoodForum_Web.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationRepository _notificationRepo;
        private readonly IUserNotificationRepository _userNotiRepo;
        private readonly IAdminNotificationRepository _adminNotiRepo;
        private readonly NotificationService _notifService;
        public NotificationController(INotificationRepository notificationRepo, IUserNotificationRepository userNotiRepo, IAdminNotificationRepository adminNotiRepo, NotificationService notifService)
        {
            _notificationRepo = notificationRepo;
            _userNotiRepo = userNotiRepo;
            _adminNotiRepo = adminNotiRepo;
            _notifService = notifService;
        }
        public async Task<IActionResult> Index(int? filter = 0, int? pageSize = 10)
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (string.IsNullOrEmpty(userJson))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            User? curUser = JsonSerializer.Deserialize<User>(userJson);
            if (curUser == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            var notifPageModel = await _notifService.GetNotifications(curUser, filter, pageSize);
            return View(notifPageModel);
        }

        public async Task<IActionResult> Component(bool showDropDown, int filter, int? pageSize, string? viewName = null)
        {
            return ViewComponent("Notifications", new { viewName, showDropDown, filter, pageSize });
        }

        public async Task<IActionResult> Read(string url, long userNotiId)
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (string.IsNullOrEmpty(userJson))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            User? curUser = JsonSerializer.Deserialize<User>(userJson);
            if (curUser == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            string? mode = HttpContext.Session.GetString("CurrentMode");
            if (curUser.Role == Role.Admin && mode != null && mode == AdminMode.Admin.ToString())
            {
                var adminNoti = await _adminNotiRepo.GetFirst(n => n.AdminNotiId == userNotiId);
                if (adminNoti != null && !adminNoti.IsRead)
                {
                    adminNoti.IsRead = true;
                    await _adminNotiRepo.Update(adminNoti);
                }
            }
            else
            {
                var userNoti = await _userNotiRepo.GetFirst(n => n.UserNotiId == userNotiId && n.UserId == curUser.UserId);
                if (userNoti != null && !userNoti.IsRead)
                {
                    userNoti.IsRead = true;
                    await _userNotiRepo.Update(userNoti);
                }
            }
            if (!string.IsNullOrEmpty(url))
            {
                url = Regex.Replace(url, @"\s+", "");
                return Redirect(url);
            }
            return RedirectToAction("Index");
        }
    }
}
