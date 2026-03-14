using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Net;
using System.Text.Json;

namespace FoodForum_Web.Controllers
{
    public class CommentController : Controller
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IDiscussionRepository _discussionRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;
        public CommentController(ICommentRepository commentRepo, IDiscussionRepository discussionRepo, INotificationRepository notificationRepo, IHubContext<NotificationHub> notifHub)
        {
            _commentRepo = commentRepo;
            _discussionRepo = discussionRepo;
            _notificationRepo = notificationRepo;
            _notifHub = notifHub;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Delete(long discussionId, long commentId)
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (string.IsNullOrEmpty(userJson))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            User curUser = JsonSerializer.Deserialize<User>(userJson);
            if (curUser == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            var commentInDb = await _commentRepo.GetFirst(c => c.CommentId == commentId);
            if (commentInDb == null)
            {
                TempData["ErrorMessage"] = "Bình luận không tồn tại!";
                return RedirectToAction("Detail", "Discussion", new { discussionId = discussionId });
            }
            if(commentInDb.UserId != curUser.UserId)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền xóa bình luận này!";
                return RedirectToAction("Detail", "Discussion", new { discussionId = discussionId });
            }
            var discussionInDb = await _discussionRepo.GetFirst(d => d.DiscussionId == discussionId);
            if (discussionInDb == null)
            {
                TempData["ErrorMessage"] = "Bài thảo luận không tồn tại!";
                return RedirectToAction("Index", "Home");
            }
            var result = await _commentRepo.Delete(commentInDb);
            if (!result)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", "Discussion", new { discussionId = discussionId });
            }
            if(discussionInDb.CommentCount > 0)
            {
                discussionInDb.CommentCount -= 1;
                await _discussionRepo.Update(discussionInDb);
            }
            TempData["SuccessMessage"] = "Xóa thành công.";
            return RedirectToAction("Detail", "Discussion", new { discussionId = discussionId });
        }

        [HttpPost]
        public async Task<IActionResult> Create(long discussionId, string comment)
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (string.IsNullOrEmpty(userJson))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            User curUser = JsonSerializer.Deserialize<User>(userJson);
            if (curUser == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Auth");
            }
            var discussionInDb = await _discussionRepo.GetFirst(d => d.DiscussionId == discussionId);
            if (discussionInDb == null)
            {
                TempData["ErrorMessage"] = "Bài thảo luận không tồn tại!";
                return RedirectToAction("Index", "Home");
            }
            string contentEncode = WebUtility.HtmlEncode(comment);
            var nComment = new Comment
            {
                DiscussionId = discussionId,
                UserId = curUser.UserId,
                Content = contentEncode,
                CreatedAt = DateTime.Now,
                Status = CensorshipStatus.Pending,
            };
            string successMessage = "Tạo bình luận thành công hãy đợi xét duyệt.";
            if (curUser.Role == Role.Admin)
            {
                nComment.Status = CensorshipStatus.Censored;
                successMessage = "Tạo bình luận thành công.";
            }
            nComment = await _commentRepo.Add(nComment);
            if (nComment == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", "Discussion", new { discussionId = discussionId });
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Comment, NotificationTarget.Discussion, curUser.UserId, discussionId, curUser.Role == Role.Admin);
            if (notifResult.Item1 > 0)
            {
                await _notifHub.Clients.Group(Role.Admin.ToString()).SendAsync("ReceiveNotification");
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = successMessage;
            return RedirectToAction("Detail", "Discussion", new { discussionId = discussionId });
        }
    }
}
