using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Hubs;
using FoodForum_Web.Models.Profiles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace FoodForum_Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly IDiscussionRepository _discussionRepo;
        private readonly IRecipeRepository _recipeRepo;
        private readonly IFollowerRepository _followerRepo;
        private readonly IUserRepository _userRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;
        public ProfileController(IFavoriteRepository favoriteRepo, IUserRepository userRepo,
            IDiscussionRepository discussionRepo, IRecipeRepository recipeRepo, IFollowerRepository followerRepo, INotificationRepository notificationRepo, IHubContext<NotificationHub> notifHub)
        {
            _favoriteRepo = favoriteRepo;
            _discussionRepo = discussionRepo;
            _recipeRepo = recipeRepo;
            _followerRepo = followerRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
            _notifHub = notifHub;
        }

        public async Task<IActionResult> Detail(long userId, int? discussionShow = 3)
        {
            User user = await _userRepo.GetFirst(u => u.UserId == userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
                return RedirectToAction("Index", "Home");
            }
            bool isFollowing = false;
            var userJson = HttpContext.Session.GetString("USER");
            if (!string.IsNullOrEmpty(userJson))
            {
                User curUser = JsonSerializer.Deserialize<User>(userJson);
                if (curUser != null)
                {
                    var follower = await _followerRepo.GetFirst(f => f.UserId == userId && f.FollowingUserId == curUser.UserId);
                    if (follower != null)
                    {
                        isFollowing = true;
                    }
                }
            }
            string[] discussionIncludes = { "User", "Topic" };
            var discussions = await _discussionRepo.GetMany(d => d.UserId == user.UserId && d.Status == CensorshipStatus.Censored, includeProperties: discussionIncludes);
            if (discussions.IsNullOrEmpty())
            {
                discussions = new List<Discussion>();
            }
            else
            {
                discussions = discussions.OrderByDescending(d => d.CreatedAt).ToList();
                if (discussionShow.HasValue && discussionShow.Value > discussions.Count())
                {
                    discussionShow = discussions.Count();
                }
                discussions = discussions.Take(discussionShow.Value).ToList();
            }
            string[] recipeIncludes = { "RecipeType" };
            var recipes = await _recipeRepo.GetMany(r => r.UserId == user.UserId && r.Status == CensorshipStatus.Censored, includeProperties: recipeIncludes);
            if (recipes.IsNullOrEmpty())
            {
                recipes = new List<Recipe>();
            }
            else
            {
                recipes = recipes.OrderByDescending(r => r.CreatedAt).ToList();
            }
            string[] favoriteIncludes = { "Recipe", "Recipe.RecipeType" };
            var favorites = await _favoriteRepo.GetMany(f => f.UserId == user.UserId, includeProperties: favoriteIncludes);
            if (favorites.IsNullOrEmpty())
            {
                favorites = new List<Favorite>();
            }
            else
            {
                favorites = favorites.OrderByDescending(f => f.CreatedAt).ToList();
            }
            var followers = await _followerRepo.GetMany(f => f.UserId == user.UserId);
            if (followers.IsNullOrEmpty())
            {
                followers = new List<Follower>();
            }
            var model = new ProfileDetailModel()
            {
                User = user,
                Discussions = discussions.ToList(),
                Recipes = recipes.ToList(),
                Favorites = favorites.ToList(),
                TotalFollowers = followers.Count(),
                TotalDiscussions = discussions.Count(),
                TotalRecipes = recipes.Count(),
                DiscussionShow = discussionShow.Value,
                IsFollowing = isFollowing,
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Follow(long userId)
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
            if (curUser.UserId == userId)
            {
                TempData["ErrorMessage"] = "Không thể theo dõi chính mình!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            var existUser = await _userRepo.GetFirst(u => u.UserId == userId && u.IsActive);
            if (existUser == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            if (existUser.IsLocked)
            {
                TempData["ErrorMessage"] = "Người dùng đã bị khóa tài khoản!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            var follower = await _followerRepo.GetFirst(f => f.UserId == userId && f.FollowingUserId == curUser.UserId);
            if(follower != null)
            {
                TempData["ErrorMessage"] = "Bạn đã theo dõi người dùng này!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            follower = new Follower()
            {
                UserId = userId,
                FollowingUserId = curUser.UserId,
                CreatedAt = DateTime.Now,
            };
            follower = await _followerRepo.Add(follower);
            if (follower == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            var result = await _notificationRepo.CreateNotification(NotificationType.Follow, NotificationTarget.User, curUser.UserId, follower.FollowerId);
            if(result.Item1 != 1)
            {
                TempData["ErrorMessage"] = $"{result.Item2}";
                await _followerRepo.Delete(follower);
                return RedirectToAction("Detail", new { userId = userId });
            }
            foreach (var notifUserId in result.Item3)
            {
                await _notifHub.Clients.Groups($"user-{notifUserId}").SendAsync("ReceiveNotification");
            }
            TempData["SuccessMessage"] = "Theo dõi thành công.";
            return RedirectToAction("Detail", new { userId = userId });
        }

        [HttpPost]
        public async Task<IActionResult> UnFollow(long userId)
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
            if (curUser.UserId == userId)
            {
                TempData["ErrorMessage"] = "Không thể theo dõi chính mình!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            var existUser = await _userRepo.GetFirst(u => u.UserId == userId && u.IsActive);
            if (existUser == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            if (existUser.IsLocked)
            {
                TempData["ErrorMessage"] = "Người dùng đã bị khóa tài khoản!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            var follower = await _followerRepo.GetFirst(f => f.UserId == userId && f.FollowingUserId == curUser.UserId);
            if (follower == null)
            {
                TempData["ErrorMessage"] = "Bạn chưa theo dõi người dùng này!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            var res = await _followerRepo.Delete(follower);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { userId = userId });
            }
            TempData["SuccessMessage"] = "Bỏ theo dõi thành công.";
            return RedirectToAction("Detail", new { userId = userId });
        }
    }
}
