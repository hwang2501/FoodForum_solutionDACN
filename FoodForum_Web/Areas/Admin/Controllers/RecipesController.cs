using BusinessObject.Models.Enum;
using BusinessObject.Models;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.SignalR;
using FoodForum_Web.Hubs;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class RecipesController : Controller
    {
        private readonly IRecipeRepository _recipeRepo;
        private readonly IUserRepository _userRepo;
        private readonly ICommentRepository _commentRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;
        public RecipesController(IRecipeRepository recipeRepo, IUserRepository userRepo, ICommentRepository commentRepo, INotificationRepository notificationRepo, IHubContext<NotificationHub> notifHub)
        {
            _recipeRepo = recipeRepo;
            _userRepo = userRepo;
            _commentRepo = commentRepo;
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
                return RedirectToAction("Index", "Home");
            }
            pageSize = pageSize ?? 10;
            pageNumber = pageNumber ?? 1;
            int totalPages = 0;
            int totalAmount = 0;
            int currentPos = 1;
            string[] includes = { "RecipeType", "User" };
            var list = await _recipeRepo.GetMany(r => r.Status != CensorshipStatus.Deleted, includeProperties: includes);
            if (list == null)
            {
                list = new List<Recipe>();
            }
            if (search != null)
            {
                list = list.Where(x => x.Title.ToLower().Contains(search.ToLower())
                                       || x.RecipeType.Title.ToLower().Contains(search.ToLower())).ToList();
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

            return View(new PagingViewModel<Recipe>()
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

        public async Task<IActionResult> Detail(long recipeId)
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
            string[] includes = { "Ratings", "User", "Galleries" };
            var recipe = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId, includeProperties: includes);
            if (recipe == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                return RedirectToAction("Index");
            }
            if (recipe.Ratings != null && recipe.Ratings.Count() > 0)
            {
                foreach (var rating in recipe.Ratings)
                {
                    rating.Comment = await _commentRepo.GetFirst(c => c.CommentId == rating.CommentId && c.Status == CensorshipStatus.Censored);
                    if (rating.Comment != null)
                    {
                        rating.User = await _userRepo.GetFirst(u => u.UserId == rating.UserId);
                    }
                }
                recipe.Ratings = recipe.Ratings.Where(r => r.Comment != null && r.User != null).ToList();
            }
            return View(recipe);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long recipeId)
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
                return RedirectToAction("Index");
            }
            recipe.Status = CensorshipStatus.Deleted;
            var res = await _recipeRepo.Update(recipe);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Xóa công thức thành công.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ChangeStatus(long recipeId, int status)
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
                return RedirectToAction("Detail", new { area = "Admin", recipeId = recipeId });
            }
            if(recipe.Status != CensorshipStatus.Pending)
            {
                TempData["ErrorMessage"] = "Công thức nấu ăn đã được duyệt hoặc đã xóa!";
                return RedirectToAction("Detail", new { area = "Admin", recipeId = recipeId });
            }
            recipe.Status = (CensorshipStatus)status;
            recipe.UpdatedAt = DateTime.Now;
            var result = await _recipeRepo.Update(recipe);
            if (!result)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { area = "Admin", recipeId = recipeId });
            }
            NotificationType notifType = NotificationType.Deny;
            if(recipe.Status == CensorshipStatus.Censored)
            {
                notifType = NotificationType.Update;
            }
            var notifResult = await _notificationRepo.CreateNotification(notifType, NotificationTarget.Recipe, curUser.UserId, recipe.RecipeId, true);
            if (notifResult.Item1 > 0)
            {
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = "Duyệt thành công.";
            return RedirectToAction("Detail", new { area = "Admin", recipeId = recipeId});
        }
    }
}
