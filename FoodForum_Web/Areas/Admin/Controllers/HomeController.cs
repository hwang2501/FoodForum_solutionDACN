using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models.Home;
using FoodForum_Web.Areas.Admin.Models.Users;
using FoodForum_Web.Models.Discussions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class HomeController : Controller
    {
        private readonly IRecipeRepository _recipeRepo;
        private readonly IUserRepository _userRepo;
        private readonly IDiscussionRepository _discussionRepo;
        private readonly ICommentRepository _commentRepo;
        public HomeController(IRecipeRepository recipeRepo, IUserRepository userRepo, IDiscussionRepository disscusionRepo, ICommentRepository commentRepo)
        {
            _recipeRepo = recipeRepo;
            _userRepo = userRepo;
            _discussionRepo = disscusionRepo;
            _commentRepo = commentRepo;
        }
        public async Task<IActionResult> Index()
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
            string? mode = HttpContext.Session.GetString("CurrentMode");
            if (mode == null || mode == AdminMode.User.ToString())
            {
                HttpContext.Session.SetString("CurrentMode", AdminMode.Admin.ToString());
            }
            var listUser = await _userRepo.GetMany(u => u.IsActive);
            var listDiscussion = await _discussionRepo.GetMany(d => d.Status != CensorshipStatus.Deleted);
            var listRecipe = await _recipeRepo.GetMany(r => r.Status != CensorshipStatus.Deleted);
            var listComment = await _commentRepo.GetMany(c => c.Status != CensorshipStatus.Deleted);
            DateTime now = DateTime.Now;
            var model = new DashboardModel();
            model.TotalDiscussions = listDiscussion.Count(d => d.Status == CensorshipStatus.Censored);
            model.TotalDiscussionsNotApproved = listDiscussion.Count(d => d.Status == CensorshipStatus.Pending);
            model.TotalRecipes = listRecipe.Count(r => r.Status == CensorshipStatus.Censored);
            model.TotalRecipesNotApproved = listRecipe.Count(r => r.Status == CensorshipStatus.Pending);
            model.TotalUsers = listUser.Count();
            model.TotalActiveUsers = listUser.Count(u => !u.IsLocked);
            model.TotalInactiveUsers = listUser.Count(u => u.IsLocked);
            model.NewUsersThisMonth = listUser.Where(u => u.Role == Role.User && u.CreatedAt.Month == now.Month && u.CreatedAt.Year == now.Year)
                .OrderByDescending(u => u.CreatedAt).Take(5).Select(u => new UserModel
                {
                    Bio = u.Bio,
                    Email = u.Email,
                    Fullname = u.Fullname,
                    UserId = u.UserId,
                    Role = u.Role,
                    Username = u.Username,
                    Avatar = u.AvatarUrl,
                    Password = "***",
                }).ToList();
            var totalDiscussionThisYear = new List<int>();
            var totalDiscussionApprovedThisYear = new List<int>();
            var totalDiscussionDenyThisYear = new List<int>();
            var totalDiscussionPendingThisYear = new List<int>();
            var totalRecipeThisYear = new List<int>();
            var totalRecipeApprovedThisYear = new List<int>();
            var totalRecipeDenyThisYear = new List<int>();
            var totalRecipePendingThisYear = new List<int>();
            for (int month = 1; month <= 12; month++)
            {
                totalDiscussionThisYear.Add(listDiscussion.Count(d => d.UpdatedAt.Month == month && d.UpdatedAt.Year == now.Year));
                totalDiscussionApprovedThisYear.Add(listDiscussion.Count(d => d.Status == CensorshipStatus.Censored && d.UpdatedAt.Month == month && d.UpdatedAt.Year == now.Year));
                totalDiscussionDenyThisYear.Add(listDiscussion.Count(d => d.Status == CensorshipStatus.NotCensored && d.UpdatedAt.Month == month && d.UpdatedAt.Year == now.Year));
                totalDiscussionPendingThisYear.Add(listDiscussion.Count(d => d.Status == CensorshipStatus.Pending && d.UpdatedAt.Month == month && d.UpdatedAt.Year == now.Year));
                totalRecipeThisYear.Add(listRecipe.Count(r => r.UpdatedAt.Month == month && r.UpdatedAt.Year == now.Year));
                totalRecipeApprovedThisYear.Add(listRecipe.Count(r => r.Status == CensorshipStatus.Censored && r.UpdatedAt.Month == month && r.UpdatedAt.Year == now.Year));
                totalRecipeDenyThisYear.Add(listRecipe.Count(r => r.Status == CensorshipStatus.NotCensored && r.UpdatedAt.Month == month && r.UpdatedAt.Year == now.Year));
                totalRecipePendingThisYear.Add(listRecipe.Count(r => r.Status == CensorshipStatus.Pending && r.UpdatedAt.Month == month && r.UpdatedAt.Year == now.Year));
            }
            model.TotalDiscussionThisYear = totalDiscussionThisYear;
            model.TotalRecipeThisYear = totalRecipeThisYear;
            model.TotalDiscussionApprovedThisYear = totalDiscussionApprovedThisYear;
            model.TotalRecipeApprovedThisYear = totalRecipeApprovedThisYear;
            model.TotalDiscussionDenyThisYear = totalDiscussionDenyThisYear;
            model.TotalRecipeDenyThisYear = totalRecipeDenyThisYear;
            model.TotalDiscussionPendingThisYear = totalDiscussionPendingThisYear;
            model.TotalRecipePendingThisYear = totalRecipePendingThisYear;
            model.TotalCommentsNotApproved = listComment.Count(c => c.DiscussionId != null && c.Status == CensorshipStatus.Pending);
            model.TotalEvaluatesNotApproved = listComment.Count(c => c.RecipeId != null && c.Status == CensorshipStatus.Pending);
            return View(model);
        }
    }
}
