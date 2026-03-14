using BusinessObject.Models.Enum;
using BusinessObject.Models;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models.Users;
using FoodForum_Web.Areas.Admin.Models;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.Mvc;
using FoodForum_Web.Areas.Admin.Models.Topics;
using System.Text.Json;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class TopicsController : Controller
    {
        private readonly IDiscussionTopicRepository _discussionTopicRepo;
        public TopicsController(IDiscussionTopicRepository discussionTopicRepo)
        {
            _discussionTopicRepo = discussionTopicRepo;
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
            //if (curUser.Role == Role.Admin)
            //{
            //    return RedirectToAction("Index", "Home", new { area = "Admin" });
            //}
            pageSize = pageSize ?? 10;
            pageNumber = pageNumber ?? 1;
            int totalPages = 0;
            int totalAmount = 0;
            int currentPos = 1;
            var list = await _discussionTopicRepo.GetMany(d => d.IsActive);
            if (list == null)
            {
                list = new List<DiscussionTopic>();
            }
            if (search != null)
            {
                list = list.Where(x => x.Title.ToLower().Contains(search.ToLower())).ToList();
            }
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

            return View(new PagingViewModel<DiscussionTopic>()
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
        public async Task<IActionResult> Create()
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
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TopicModel model)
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
            var validObj = model.IsCreateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            var existTitle = await _discussionTopicRepo.GetFirst(t => t.Title == model.Title && t.IsActive);
            if (existTitle != null)
            {
                TempData["ErrorMessage"] = "Đã tồn tại chủ đề!";
                return View(model);
            }
            DiscussionTopic nTopic = new DiscussionTopic()
            {
                CreatedAt = DateTime.Now,
                Title = model.Title,
                TotalDiscussions = 0,
                IsActive = true,
            };
            nTopic = await _discussionTopicRepo.Add(nTopic);
            if (nTopic == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            TempData["SuccessMessage"] = "Tạo chủ đề thành công.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Update(long topicId)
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
            var topicInDb = await _discussionTopicRepo.GetFirst(t => t.TopicId == topicId);
            if (topicInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy chủ đề!";
                return RedirectToAction("Index");
            }
            return View(new TopicModel()
            {
                TopicId = topicInDb.TopicId,
                Title = topicInDb.Title,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(TopicModel model)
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
            if (model.TopicId == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã chủ đề!";
                return RedirectToAction("Index");
            }
            var validObj = model.IsUpdateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            var topicInDb = await _discussionTopicRepo.GetFirst(t => t.TopicId == model.TopicId);
            if (topicInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã chủ đề!";
                return RedirectToAction("Index");
            }
            var existTitle = await _discussionTopicRepo.GetFirst(t => t.TopicId != topicInDb.TopicId && t.Title == model.Title && t.IsActive);
            if (existTitle != null)
            {
                TempData["ErrorMessage"] = "Đã tồn tại chủ đề!";
                return View(model);
            }
            if (model.Title != topicInDb.Title)
            {
                topicInDb.Title = model.Title;
            }
            var res = await _discussionTopicRepo.Update(topicInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            TempData["SuccessMessage"] = "Cập nhật chủ đề thành công.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long topicId)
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
            var topicInDb = await _discussionTopicRepo.GetFirst(t => t.TopicId == topicId);
            if (topicInDb == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            topicInDb.IsActive = false;
            var res = await _discussionTopicRepo.Update(topicInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Xóa chủ đề thành công.";
            return RedirectToAction("Index");
        }
    }
}
