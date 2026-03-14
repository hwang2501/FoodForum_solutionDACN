using BusinessObject.Models.Enum;
using BusinessObject.Models;
using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FoodForum_Web.Areas.Admin.Models;
using System.ComponentModel.Design;
using Microsoft.AspNetCore.SignalR;
using FoodForum_Web.Hubs;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class CommentsController : Controller
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IRecipeRepository _recipeRepo;
        private readonly IRatingRepository _ratingRepo;
        private readonly IDiscussionRepository _discussionRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;
        public CommentsController(ICommentRepository commentRepo,
            IRecipeRepository recipeRepo, IRatingRepository ratingRepo, IDiscussionRepository discussionRepo, IHubContext<NotificationHub> notifHub, INotificationRepository notificationRepo)
        {
            _commentRepo = commentRepo;
            _recipeRepo = recipeRepo;
            _ratingRepo = ratingRepo;
            _discussionRepo = discussionRepo;
            _notifHub = notifHub;
            _notificationRepo = notificationRepo;
        }
        public async Task<IActionResult> Recipe(long recipeId, string? search, string? pagingAction, int? pageNumber, int? pageSize)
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
                return RedirectToAction("Index", "Home");
            }
            var recipe = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
            if (recipe == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                return RedirectToAction("Detail", "Recipes", new { area = "Admin", recipeId = recipeId });
            }
            ViewBag.RecipeId = recipeId;
            ViewBag.Title = recipe.Title;
            pageSize = pageSize ?? 10;
            pageNumber = pageNumber ?? 1;
            int totalPages = 0;
            int totalAmount = 0;
            int currentPos = 1;
            string[] includes = { "User" };
            var list = await _commentRepo.GetMany(r => r.RecipeId != null && r.RecipeId == recipeId && r.User.Role != Role.Admin && r.Status != CensorshipStatus.Deleted, includeProperties: includes);
            if (list == null)
            {
                list = new List<Comment>();
            }
            if (search != null)
            {
                list = list.Where(x => x.Content.ToLower().Contains(search.ToLower())).ToList();
            }
            list = list.OrderByDescending(x => x.Status == CensorshipStatus.Pending).ThenByDescending(x => x.CreatedAt).ToList();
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
            return View(new PagingViewModel<Comment>()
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

        public async Task<IActionResult> Discussion(long discussionId, string? search, string? pagingAction, int? pageNumber, int? pageSize)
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
                return RedirectToAction("Index", "Home");
            }
            var discussion = await _discussionRepo.GetFirst(r => r.DiscussionId == discussionId);
            if (discussion == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy bài viết!";
                return RedirectToAction("Detail", "Discussions", new { area = "Admin", discussionId = discussionId });
            }
            ViewBag.DiscussionId = discussionId;
            ViewBag.Title = discussion.Title;
            pageSize = pageSize ?? 10;
            pageNumber = pageNumber ?? 1;
            int totalPages = 0;
            int totalAmount = 0;
            int currentPos = 1;
            string[] includes = { "User" };
            var list = await _commentRepo.GetMany(r => r.DiscussionId != null && r.DiscussionId == discussionId && r.User.Role != Role.Admin && r.Status != CensorshipStatus.Deleted, includeProperties: includes);
            if (list == null)
            {
                list = new List<Comment>();
            }
            if (search != null)
            {
                list = list.Where(x => x.Content.ToLower().Contains(search.ToLower())).ToList();
            }
            list = list.OrderByDescending(x => x.Status == CensorshipStatus.Pending).ThenByDescending(x => x.CreatedAt).ToList();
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
            return View(new PagingViewModel<Comment>()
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

        [HttpGet]
        public async Task<IActionResult> Delete(long? discussionId, long? recipeId, long commentId)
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
                return RedirectToAction("Index", "Home");
            }
            if (discussionId == null && recipeId == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức hoặc bài viết!";
                return RedirectToAction("Index", "Users", new { area = "Admin" });
            }
            if (recipeId != null)
            {
                var recipe = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
                if (recipe == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                ViewBag.RecipeId = recipeId;
                ViewBag.Title = recipe.Title;
                var comment = await _commentRepo.GetFirst(c => c.CommentId == commentId);
                if (comment == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bình luận!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                CensorshipStatus oldStatus = comment.Status;
                comment.Status = CensorshipStatus.Deleted;
                var res = await _commentRepo.Update(comment);
                if (!res)
                {
                    TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                if (oldStatus == CensorshipStatus.Censored)
                {
                    var rating = await _ratingRepo.GetFirst(r => r.RecipeId == recipeId && r.CommentId == commentId);
                    if (rating != null)
                    {
                        recipe.CommentCount -= 1;
                        if (recipe.CommentCount > 0)
                        {
                            recipe.AverageRating = (recipe.AverageRating * (recipe.CommentCount + 1) - (int)rating.Score) / recipe.CommentCount;
                        }
                        else
                        {
                            recipe.AverageRating = 0;
                        }
                        await _recipeRepo.Update(recipe);
                    }
                }
                TempData["SuccessMessage"] = "Xóa bình luận thành công.";
                return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
            }
            else if (discussionId != null)
            {
                var discussion = await _discussionRepo.GetFirst(r => r.DiscussionId == discussionId);
                if (discussion == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bài viết!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                ViewBag.DiscussionId = discussionId;
                ViewBag.Title = discussion.Title;
                var comment = await _commentRepo.GetFirst(c => c.CommentId == commentId);
                if (comment == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bình luận!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                CensorshipStatus oldStatus = comment.Status;
                comment.Status = CensorshipStatus.Deleted;
                var res = await _commentRepo.Update(comment);
                if (!res)
                {
                    TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                if (oldStatus == CensorshipStatus.Censored)
                {
                    if(discussion.CommentCount > 0)
                    {
                        discussion.CommentCount -= 1;
                    } else
                    {
                        discussion.CommentCount = 0;
                    }
                    await _discussionRepo.Update(discussion);
                }
                TempData["SuccessMessage"] = "Xóa bình luận thành công.";
                return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
            }
            TempData["ErrorMessage"] = "Không tìm thấy công thức hoặc bài viết!";
            return RedirectToAction("Index", "Users", new { area = "Admin" });
        }

        public async Task<IActionResult> ChangeStatus(long? discussionId, long? recipeId, long commentId, int status)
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
                return RedirectToAction("Index", "Home");
            }
            if (discussionId == null && recipeId == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức hoặc bài viết!";
                return RedirectToAction("Index", "Users", new { area = "Admin" });
            }
            if (recipeId != null)
            {
                var recipe = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
                if (recipe == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                ViewBag.RecipeId = recipeId;
                ViewBag.Title = recipe.Title;
                var comment = await _commentRepo.GetFirst(c => c.CommentId == commentId);
                if (comment == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bình luận!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                if (comment.Status != CensorshipStatus.Pending)
                {
                    TempData["ErrorMessage"] = "Bình luận đã được duyệt hoặc đã xóa!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                comment.Status = (CensorshipStatus)status;
                var result = await _commentRepo.Update(comment);
                if (!result)
                {
                    TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                    return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
                }
                NotificationType notifType = NotificationType.Deny;
                NotificationTarget notifTarget = NotificationTarget.RecipeComment;
                long targetId = comment.CommentId;
                if (comment.Status == CensorshipStatus.Censored)
                {
                    var rating = await _ratingRepo.GetFirst(r => r.RecipeId == recipeId && r.CommentId == commentId);
                    if (rating != null)
                    {
                        recipe.CommentCount += 1;
                        recipe.AverageRating = (recipe.AverageRating * (recipe.CommentCount - 1) + (int)rating.Score) / recipe.CommentCount;
                        await _recipeRepo.Update(recipe);
                    }
                    notifType = NotificationType.Comment;
                    notifTarget = NotificationTarget.Recipe;
                    targetId = recipe.RecipeId;
                }
                var notifResult = await _notificationRepo.CreateNotification(notifType, notifTarget, curUser.UserId, targetId, true);
                if (notifResult.Item1 > 0)
                {
                    foreach (var userId in notifResult.Item3)
                    {
                        await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                    }
                }
                TempData["SuccessMessage"] = "Duyệt thành công.";
                return RedirectToAction("Recipe", new { area = "Admin", recipeId = recipeId });
            }
            else if (discussionId != null)
            {
                var discussion = await _discussionRepo.GetFirst(r => r.DiscussionId == discussionId);
                if (discussion == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bài viết!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                ViewBag.DiscussionId = discussionId;
                ViewBag.Title = discussion.Title;
                var comment = await _commentRepo.GetFirst(c => c.CommentId == commentId);
                if (comment == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bình luận!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                if (comment.Status != CensorshipStatus.Pending)
                {
                    TempData["ErrorMessage"] = "Bình luận đã được duyệt hoặc đã xóa!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                comment.Status = (CensorshipStatus)status;
                var result = await _commentRepo.Update(comment);
                if (!result)
                {
                    TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                    return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
                }
                NotificationType notifType = NotificationType.Deny;
                NotificationTarget notifTarget = NotificationTarget.DiscussionComment;
                long targetId = comment.CommentId;
                if (comment.Status == CensorshipStatus.Censored)
                {
                    discussion.CommentCount += 1;
                    await _discussionRepo.Update(discussion);
                    notifType = NotificationType.Comment;
                    notifTarget = NotificationTarget.Discussion;
                    targetId = discussion.DiscussionId;
                }
                var notifResult = await _notificationRepo.CreateNotification(notifType, notifTarget, curUser.UserId, targetId, true);
                if (notifResult.Item1 > 0)
                {
                    foreach (var userId in notifResult.Item3)
                    {
                        await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                    }
                }
                TempData["SuccessMessage"] = "Duyệt thành công.";
                return RedirectToAction("Discussion", new { area = "Admin", discussionId = discussionId });
            }
            TempData["ErrorMessage"] = "Không tìm thấy công thức hoặc bài viết!";
            return RedirectToAction("Index", "Users", new { area = "Admin" });
        }
    }
}
