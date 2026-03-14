using BusinessObject.Models.Enum;
using BusinessObject.Models;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;
using iText.StyledXmlParser.Jsoup.Nodes;
using Microsoft.AspNetCore.SignalR;
using FoodForum_Web.Hubs;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class DiscussionsController : Controller
    {
        private readonly IDiscussionRepository _discussionRepo;
        private readonly IUserRepository _userRepo;
        private readonly IDiscussionTopicRepository _discussionTopicRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;
        public DiscussionsController(IDiscussionRepository discussionRepo, 
            IUserRepository userRepo, IDiscussionTopicRepository discussionTopicRepo, INotificationRepository notificationRepo, IHubContext<NotificationHub> notifHub)
        {
            _discussionRepo = discussionRepo;
            _userRepo = userRepo;
            _discussionTopicRepo = discussionTopicRepo;
            _notificationRepo = notificationRepo;
            _notifHub = notifHub;
        }
        public async Task<IActionResult> Index(string? search, string? pagingAction, int? pageNumber, int? pageSize)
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
            if (curUser.Role != Role.Admin)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền để dùng hành động này!";
                return RedirectToAction("Index", "Home");
            }
            pageSize = pageSize ?? 10;
            pageNumber = pageNumber ?? 1;
            int totalPages = 0;
            int totalAmount = 0;
            int currentPos = 1;
            string[] includes = { "Topic", "User" };
            var list = await _discussionRepo.GetMany(r => r.Status != CensorshipStatus.Deleted, includeProperties: includes);
            if (list == null)
            {
                list = new List<Discussion>();
            }
            if (search != null)
            {
                list = list.Where(x => x.Title.ToLower().Contains(search.ToLower())
                                       || x.Topic.Title.ToLower().Contains(search.ToLower())).ToList();
            }
            list = list.OrderByDescending(x => x.Status == CensorshipStatus.Pending).ThenByDescending(x => x.UpdatedAt).ThenByDescending(x => x.CreatedAt).ToList();
            if (pageSize != null && pageNumber != null)
            {
                totalAmount = list.Count();
                totalPages = (int)Math.Ceiling((double)totalAmount / (double)pageSize);
                if (pagingAction != null)
                {
                    switch (pagingAction)
                    {
                        case "Next":
                            if (pageNumber < totalPages)
                            {
                                pageNumber++;
                            }
                            break;
                        case "Back":
                            if (pageNumber > 1)
                            {
                                pageNumber--;
                            }
                            break;
                    }
                }
                list = list.Skip((pageNumber.Value - 1) * pageSize.Value)
                                           .Take(pageSize.Value)
                                           .ToList();
                if (pageNumber.Value > 1)
                {
                    currentPos = (pageNumber.Value - 1) * pageSize.Value + 1;
                }
            }

            return View(new PagingViewModel<Discussion>()
            {
                List = list,
                PageNumber = pageNumber.Value,
                PageSize = pageSize.Value,
                TotalPages = totalPages,
                TotalAmount = totalAmount,
                CurrentPosition = currentPos,
                Search = search
            });
        }

        public async Task<IActionResult> Detail(long discussionId)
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
            if (curUser.Role != Role.Admin)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền để dùng hành động này!";
                return RedirectToAction("Index");
            }
            string[] includes = { "User", "Topic", "Comments" };
            var discussion = await _discussionRepo.GetFirst(d => d.DiscussionId == discussionId, includeProperties: includes);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Bài viết không tồn tại!";
                return RedirectToAction("Index");
            }
            if (discussion.Comments != null && discussion.Comments.Count() > 0)
            {
                discussion.Comments = discussion.Comments.Where(c => c.Status == CensorshipStatus.Censored).ToList();
                foreach (var c in discussion.Comments)
                {
                    c.User = await _userRepo.GetFirst(u => u.UserId == c.UserId);
                }
            }
            return View(discussion);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long discussionId)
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
            if (curUser.Role != Role.Admin)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền để dùng hành động này!";
                return RedirectToAction("Index");
            }
            string[] includes = { "Topic" };
            var discussion = await _discussionRepo.GetFirst(r => r.DiscussionId == discussionId, includeProperties: includes);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy bài viết!";
                return RedirectToAction("Index");
            }
            CensorshipStatus oldStatus = discussion.Status;
            discussion.Status = CensorshipStatus.Deleted;
            var res = await _discussionRepo.Update(discussion);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            if (oldStatus == CensorshipStatus.Censored)
            {
                if(discussion.Topic.TotalDiscussions > 0)
                {
                    discussion.Topic.TotalDiscussions -= 1;
                } else
                {
                    discussion.Topic.TotalDiscussions = 0;
                }
                await _discussionTopicRepo.Update(discussion.Topic);
            }
            TempData["SuccessMessage"] = "Xóa bài viết thành công.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ChangeStatus(long discussionId, int status)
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
            if (curUser.Role != Role.Admin)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền để dùng hành động này!";
                return RedirectToAction("Index");
            }
            string[] includes = { "Topic" };
            var discussion = await _discussionRepo.GetFirst(r => r.DiscussionId == discussionId, includeProperties: includes);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy bài viết!";
                return RedirectToAction("Detail", new { area = "Admin", discussionId = discussionId });
            }
            if (discussion.Status != CensorshipStatus.Pending)
            {
                TempData["ErrorMessage"] = "Bài viết đã được duyệt hoặc đã xóa!";
                return RedirectToAction("Detail", new { area = "Admin", discussionId = discussionId });
            }
            discussion.Status = (CensorshipStatus)status;
            discussion.UpdatedAt = DateTime.Now;
            var result = await _discussionRepo.Update(discussion);
            if (!result)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { area = "Admin", discussionId = discussionId });
            }
            NotificationType notifType = NotificationType.Deny;
            if (discussion.Status == CensorshipStatus.Censored)
            {
                discussion.Topic.TotalDiscussions += 1;
                await _discussionTopicRepo.Update(discussion.Topic);
                notifType = NotificationType.Update;
            }
            var notifResult = await _notificationRepo.CreateNotification(notifType, NotificationTarget.Discussion, curUser.UserId, discussion.DiscussionId, true);
            if (notifResult.Item1 > 0)
            {
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = "Duyệt thành công.";
            return RedirectToAction("Detail", new { area = "Admin", discussionId = discussionId });
        }

        public async Task<IActionResult> SetPriority(string idsPriorityData)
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
            if (curUser.Role != Role.Admin)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền để dùng hành động này!";
                return RedirectToAction("Index");
            }
            var idsPriority = idsPriorityData.Split(",").Select(id => long.Parse(id));
            if(idsPriority == null || idsPriority.Count() == 0)
            {
                TempData["ErrorMessage"] = "Bạn chưa chọn bài viết để ưu tiên!";
                return RedirectToAction("Index");
            }
            string[] includes = { "Topic" };
            var discussions = await _discussionRepo.GetMany(r => idsPriority.Contains(r.DiscussionId) && r.Status == CensorshipStatus.Censored, includeProperties: includes);
            if (discussions.IsNullOrEmpty())
            {
                TempData["ErrorMessage"] = "Không tìm thấy bài viết nào để chọn ưu tiên!";
                return RedirectToAction("Index");
            }
            foreach(var discussion in discussions)
            {
                if(discussion.PriorityLevel == null)
                {
                    discussion.PriorityLevel = PriorityLevel.PRIORITY;
                } else
                {
                    discussion.PriorityLevel = null;
                }
            }
            var res = await _discussionRepo.UpdateRange(discussions);
            if(!res)
            {
                TempData["ErrorMessage"] = "Lỗi kêt nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = $"Cập nhật ưu tiên {discussions.Count()} thành công {idsPriority.Count() - discussions.Count()} thất bại.";
            return RedirectToAction("Index");
        }
    }
}
