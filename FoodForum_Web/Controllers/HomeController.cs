using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Models;
using FoodForum_Web.Models.Home;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Text.Json;

namespace FoodForum_Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IDiscussionTopicRepository _discussionTopicRepo;
        private readonly IUserRepository _userRepo;
        private readonly IFollowerRepository _followerRepo;

        public HomeController(ILogger<HomeController> logger, IDiscussionTopicRepository discussionTopicRepo, IUserRepository userRepo, IFollowerRepository followerRepo)
        {
            _logger = logger;
            _discussionTopicRepo = discussionTopicRepo;
            _userRepo = userRepo;
            _followerRepo = followerRepo;
        }

        public async Task<IActionResult> Index()
        {
            string[] includes = { "Discussions" };
            var topics = await _discussionTopicRepo.GetMany(dt => dt.IsActive, includeProperties: includes);
            if(topics == null)
            {
                topics = new List<DiscussionTopic>();
            }
            if(topics.Count() > 0)
            {
                foreach (var topic in topics)
                {
                    if (topic.Discussions != null && topic.Discussions.Count() > 0)
                    {
                        topic.Discussions = topic.Discussions.Where(d => d.Status == CensorshipStatus.Censored).ToList();
                        foreach (var discussion in topic.Discussions)
                        {
                            discussion.User = await _userRepo.GetFirst(u => u.UserId == discussion.UserId);
                        }
                    }
                }
            }
            int totalUsers = 0;
            var users = await _userRepo.GetMany(u => u.IsActive && !u.IsLocked);
            var followerUsers = new List<User>();
            if(users.IsNullOrEmpty())
            {
                users = new List<User>();
            } else
            {
                totalUsers = users.Count();
                var userJson = HttpContext.Session.GetString("USER");
                if (!string.IsNullOrEmpty(userJson))
                {
                    User curUser = JsonSerializer.Deserialize<User>(userJson);
                    if (curUser != null)
                    {
                        users = users.Where(u => u.UserId != curUser.UserId).ToList();
                        totalUsers = users.Count();
                        var followers = await _followerRepo.GetMany(f => f.FollowingUserId == curUser.UserId);
                        if(!followers.IsNullOrEmpty())
                        {
                            var userIds = followers.Select(f => f.UserId).ToList();
                            followerUsers = users.Where(u => userIds.Contains(u.UserId)).ToList();
                            users = users.Where(u => !userIds.Contains(u.UserId)).ToList();
                        }
                    }
                }     
            }
            string? mode = HttpContext.Session.GetString("CurrentMode");
            if(mode == null || mode == AdminMode.Admin.ToString())
            {
                var user = ViewUtils.GetSessionUser(HttpContext);
                if (user != null && user.Role == Role.Admin)
                {
                    HttpContext.Session.SetString("CurrentMode", AdminMode.User.ToString());
                }
            }
            return View(new IndexPageModel()
            {
                Topics = topics,
                TotalUsers = totalUsers,
                Users = users,
                FollowingUsers = followerUsers,
            });
        }

        public IActionResult Rules()
        {
            return View();
        }

        public IActionResult Warnings()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
