using BusinessObject.Models.Enum;
using BusinessObject.Models;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models.Topics;
using FoodForum_Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FoodForum_Web.Areas.Admin.Models.RecipeTypes;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class RecipeTypesController : Controller
    {
        private readonly IRecipeTypeRepository _recipeTypeRepo;
        public RecipeTypesController(IRecipeTypeRepository recipeTypeRepo) {

            _recipeTypeRepo = recipeTypeRepo;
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
            var list = await _recipeTypeRepo.GetMany(rt => rt.IsActive);
            if (list == null)
            {
                list = new List<RecipeType>();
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

            return View(new PagingViewModel<RecipeType>()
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
        public async Task<IActionResult> Create(RecipeTypeModel model)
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
            var existTitle = await _recipeTypeRepo.GetFirst(rt => rt.Title == model.Title && rt.IsActive);
            if (existTitle != null)
            {
                TempData["ErrorMessage"] = "Đã tồn tại chuyên mục nấu ăn!";
                return View(model);
            }
            RecipeType nRecipeType = new RecipeType()
            {
                Title = model.Title,
                IsActive = true,
            };
            nRecipeType = await _recipeTypeRepo.Add(nRecipeType);
            if (nRecipeType == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            TempData["SuccessMessage"] = "Tạo chuyên mục nấu ăn thành công.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Update(long recipeTypeId)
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
            var recipeTypeInDb = await _recipeTypeRepo.GetFirst(t => t.RecipeTypeId == recipeTypeId);
            if (recipeTypeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy chuyên mục nấu ăn!";
                return RedirectToAction("Index");
            }
            return View(new RecipeTypeModel()
            {
                RecipeTypeId = recipeTypeInDb.RecipeTypeId,
                Title = recipeTypeInDb.Title
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(RecipeTypeModel model)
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
            if (model.RecipeTypeId == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã chuyên mục nấu ăn!";
                return RedirectToAction("Index");
            }
            var validObj = model.IsUpdateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            var recipeTypeInDb = await _recipeTypeRepo.GetFirst(t => t.RecipeTypeId == model.RecipeTypeId);
            if (recipeTypeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã chuyên mục nấu ăn!";
                return RedirectToAction("Index");
            }
            var existTitle = await _recipeTypeRepo.GetFirst(rt => rt.RecipeTypeId != recipeTypeInDb.RecipeTypeId && rt.Title == model.Title && rt.IsActive);
            if (existTitle != null)
            {
                TempData["ErrorMessage"] = "Đã tồn tại chuyên mục nấu ăn!";
                return View(model);
            }
            if (model.Title != recipeTypeInDb.Title)
            {
                recipeTypeInDb.Title = model.Title;
            }
            var res = await _recipeTypeRepo.Update(recipeTypeInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            TempData["SuccessMessage"] = "Cập nhật chuyên mục nấu ăn thành công.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long recipeTypeId)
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
            var recipeTypeInDb = await _recipeTypeRepo.GetFirst(t => t.RecipeTypeId == recipeTypeId);
            if (recipeTypeInDb == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            recipeTypeInDb.IsActive = false;
            var res = await _recipeTypeRepo.Update(recipeTypeInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Xóa chuyên mục nấu ăn thành công.";
            return RedirectToAction("Index");
        }
    }
}
