using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models;
using FoodForum_Web.Hubs;
using FoodForum_Web.Models.Discussions;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using System.Drawing.Printing;
using System.Net;
using System.Text.Json;

namespace FoodForum_Web.Controllers
{
    public class DiscussionController : Controller
    {

        private readonly IDiscussionRepository _discussionRepo;
        private readonly IDiscussionTopicRepository _discussionTopicRepo;
        private readonly IUserRepository _userRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;
        public DiscussionController(IDiscussionRepository discussionRepo, IDiscussionTopicRepository discussionTopicRepo
            , IUserRepository userRepo, INotificationRepository notificationRepo, IHubContext<NotificationHub> notifHub)
        {
            _userRepo = userRepo;
            _discussionRepo = discussionRepo;
            _discussionTopicRepo = discussionTopicRepo;
            _notificationRepo = notificationRepo;
            _notifHub = notifHub;
        }

        public async Task<IActionResult> Index(long topicId, string? search, int? sortTimeUpdated, int? sortOrder, int? status, string? pagingAction, int? pageNumber = null)
        {
            var topic = await _discussionTopicRepo.GetFirst(t => t.TopicId == topicId);
            if (topic == null)
            {
                TempData["ErrorMessage"] = "Chủ đề không tồn tại!";
                return RedirectToAction("Index", "Home");
            }
            int pageSize = 10;
            pageNumber = pageNumber ?? 1;
            int totalPages = 0;
            int totalAmount = 0;
            int currentPos = 1;
            string[] includes = { "User", "Topic" };
            var list = await _discussionRepo.GetMany(d => d.TopicId == topicId && d.Status == CensorshipStatus.Censored, includeProperties: includes);
            if(list == null)
            {
                list = new List<Discussion>();
            } else
            {
                if(search != null)
                {
                    ViewBag.search = search;
                    list = list.Where(x => VietnameseHelper.ContainsIgnoreVietnamese(x.Title, search));
                }
                if(status != null)
                {
                    list = list.Where(x => x.Status == (CensorshipStatus)status).ToList();
                }
                if(sortTimeUpdated != null)
                {
                    DateTime sortTime = DateTime.Now.Date;
                    switch(sortTimeUpdated.Value)
                    {
                        case 1:
                            list = list.Where(x => x.UpdatedAt.Date >= sortTime).ToList();
                            break;
                        case 2:
                            list = list.Where(x => x.UpdatedAt.Date >= sortTime.AddDays(-7)).ToList();
                            break;
                        case 3:
                            list = list.Where(x => x.UpdatedAt.Date >= sortTime.AddMonths(-1)).ToList();
                            break;
                        case 4:
                            list = list.Where(x => x.UpdatedAt.Date >= sortTime.AddYears(-1)).ToList();
                            break;
                    }
                    ViewBag.sortTimeUpdated = sortTimeUpdated;
                }
                if(sortOrder != null)
                {
                    switch(sortOrder.Value)
                    {
                        case 1:
                            list = list.OrderBy(x => x.UpdatedAt).ThenBy(x => x.CreatedAt);
                            break;
                        case 0:
                            list = list.OrderByDescending(x => x.UpdatedAt).ThenByDescending(x => x.CreatedAt);
                            break;
                    }
                    ViewBag.sortOrder = sortOrder;
                } else
                {
                    list = list.OrderByDescending(x => x.UpdatedAt).ThenByDescending(x => x.CreatedAt);
                }
                list = list.OrderByDescending(x => x.PriorityLevel != null && x.PriorityLevel == PriorityLevel.PRIORITY);
                if (pageNumber != null)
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
                    list = list.Skip((pageNumber.Value - 1) * pageSize)
                                               .Take(pageSize)
                                               .ToList();
                    if (pageNumber.Value > 1)
                    {
                        currentPos = (pageNumber.Value - 1) * pageSize + 1;
                    }
                }
            }
            ViewBag.TopicId = topicId;
            return View(new DiscussionPageModel()
            {
                PagingViewModel = new PagingViewModel<Discussion>()
                {
                    List = list,
                    PageNumber = pageNumber.Value,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    TotalAmount = totalAmount,
                    CurrentPosition = currentPos,
                },
                Topic = topic,
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create(long? topicId)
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
            if(topicId != null)
            {
                var topic = await _discussionTopicRepo.GetFirst(dt => dt.TopicId == topicId && dt.IsActive);
                if(topic == null)
                {
                    TempData["ErrorMessage"] = "Không tồn tại mã chủ đề!";
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Topic = topic;
            } else
            {
                var topics = await _discussionTopicRepo.GetMany(dt => dt.IsActive);
                ViewBag.Topics = topics.Select(t => new SelectListItem { Value = t.TopicId.ToString(), Text = t.Title }).ToList();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DiscussionModel model, string? redirectPath)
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
            var topics = await _discussionTopicRepo.GetMany(dt => dt.IsActive);
            ViewBag.Topics = topics.Select(t => new SelectListItem { Value = t.TopicId.ToString(), Text = t.Title }).ToList();
            var validObj = model.IsCreateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            var topic = await _discussionTopicRepo.GetFirst(t => t.TopicId == model.TopicId);
            if(topic == null)
            {
                TempData["ErrorMessage"] = "Chủ đề không tồn tại!";
                return View(model);
            }
            string contentEncode = WebUtility.HtmlEncode(model.Content);
            var nDiscussion = new Discussion()
            {
                Title = model.Title,
                TopicId = model.TopicId,
                Content = contentEncode,
                CommentCount = 0,
                ViewCount = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                UserId = curUser.UserId,
                Status = CensorshipStatus.Pending,
            };
            string successMessage = "Tạo bài viết thành công hãy đợi xét duyệt.";
            if(curUser.Role == Role.Admin)
            {
                nDiscussion.Status = CensorshipStatus.Censored;
                successMessage = "Tạo bài viết thành công.";
            }
            nDiscussion = await _discussionRepo.Add(nDiscussion);
            if (nDiscussion == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Create, NotificationTarget.Discussion, curUser.UserId, nDiscussion.DiscussionId, curUser.Role == Role.Admin);
            if (notifResult.Item1 > 0)
            {
                await _notifHub.Clients.Group(Role.Admin.ToString()).SendAsync("ReceiveNotification");
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = successMessage;
            if(redirectPath != null)
            {
                return Redirect(redirectPath);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Update(long discussionId)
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
            string[] includes = { "Topic" };
            var discussion = await _discussionRepo.GetFirst(d => d.DiscussionId == discussionId, includeProperties: includes);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Bài viết không tồn tại!";
                return RedirectToAction("Index", "Home");
            }
            if (discussion.UserId != curUser.UserId)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa bài viết này!";
                return RedirectToAction("Index", "Home");
            }
            var topics = await _discussionTopicRepo.GetMany(dt => dt.IsActive);
            ViewBag.Topics = topics.Select(t => new SelectListItem { Value = t.TopicId.ToString(), Text = t.Title, Selected = discussion.TopicId == t.TopicId }).ToList();
            return View(new DiscussionModel()
            {
                DiscussionId = discussion.DiscussionId,
                Title = discussion.Title,
                TopicId = discussion.TopicId,
                Content = discussion.Content,
                Discussion = discussion,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(DiscussionModel model)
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
            string[] includes = { "Topic" };
            var discussionInDb = await _discussionRepo.GetFirst(d => d.DiscussionId == model.DiscussionId, includeProperties: includes);
            if (discussionInDb == null)
            {
                TempData["ErrorMessage"] = "Bài viết không tồn tại!";
                return RedirectToAction("Detail", new { discussionId = model.DiscussionId });
            }
            if (discussionInDb.UserId != curUser.UserId)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa bài viết này!";
                return RedirectToAction("Detail", new { discussionId = model.DiscussionId });
            }
            model.Discussion = discussionInDb;
            var topics = await _discussionTopicRepo.GetMany(dt => dt.IsActive);
            ViewBag.Topics = topics.Select(t => new SelectListItem { Value = t.TopicId.ToString(), Text = t.Title, Selected = discussionInDb.TopicId == t.TopicId }).ToList();
            var validObj = model.IsUpdateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            string contentEncode = WebUtility.HtmlEncode(model.Content);
            if(discussionInDb.Title != model.Title)
            {
                discussionInDb.Title = model.Title;
            }
            if(discussionInDb.TopicId != model.TopicId)
            {
                discussionInDb.TopicId = model.TopicId;
            }
            if (discussionInDb.Content != contentEncode)
            {
                discussionInDb.Content = contentEncode;
            }
            CensorshipStatus oldStatus = discussionInDb.Status;
            discussionInDb.Status = CensorshipStatus.Pending;
            string successMessage = "Cập nhật bài viết thành công hãy đợi xét duyệt.";
            if (curUser.Role == Role.Admin)
            {
                discussionInDb.Status = CensorshipStatus.Censored;
                successMessage = "Cập nhật bài viết thành công.";
            }
            discussionInDb.UpdatedAt = DateTime.Now;
            var res = await _discussionRepo.Update(discussionInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            if(discussionInDb.Status == CensorshipStatus.Pending && oldStatus == CensorshipStatus.Censored)
            {
                if(discussionInDb.Topic.TotalDiscussions > 0)
                {
                    discussionInDb.Topic.TotalDiscussions -= 1;
                } else
                {
                    discussionInDb.Topic.TotalDiscussions = 0;
                }
                await _discussionTopicRepo.Update(discussionInDb.Topic);
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Update, NotificationTarget.Discussion, curUser.UserId, discussionInDb.DiscussionId, curUser.Role == Role.Admin);
            if (notifResult.Item1 > 0)
            {
                await _notifHub.Clients.Group(Role.Admin.ToString()).SendAsync("ReceiveNotification");
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = successMessage;
            return RedirectToAction("Detail", new { discussionId = model.DiscussionId });
        }

        [HttpGet]
        public async Task<IActionResult> Detail(long discussionId)
        {
            string[] includes = { "User", "Topic", "Comments" };
            var discussion = await _discussionRepo.GetFirst(d => d.DiscussionId == discussionId, includeProperties: includes);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Bài viết không tồn tại!";
                return RedirectToAction("Index", "Home");
            }
            if(discussion.Comments != null && discussion.Comments.Count() > 0)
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
            string[] includes = { "Topic" };
            var discussion = await _discussionRepo.GetFirst(d => d.DiscussionId == discussionId, includeProperties: includes);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Bài viết không tồn tại!";
                return RedirectToAction("Detail", new { discussionId = discussionId });
            }
            if (discussion.UserId != curUser.UserId)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền xóa bài viết này!";
                return RedirectToAction("Detail", new { discussionId = discussionId });
            }
            CensorshipStatus oldStatus = discussion.Status;
            discussion.Status = CensorshipStatus.Deleted;
            var res = await _discussionRepo.Update(discussion);
            if(!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { discussionId = discussionId });
            }
            if (oldStatus == CensorshipStatus.Censored)
            {
                if (discussion.Topic.TotalDiscussions > 0)
                {
                    discussion.Topic.TotalDiscussions -= 1;
                }
                else
                {
                    discussion.Topic.TotalDiscussions = 0;
                }
                await _discussionTopicRepo.Update(discussion.Topic);
            }
            TempData["SuccessMessage"] = "Xóa bài viết thành công.";
            return RedirectToAction("Index", new { topicId = discussion.TopicId});
        }
    }
}
