using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Areas.Admin.Models;
using FoodForum_Web.Areas.Admin.Models.Users;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Drawing.Printing;
using System.Text.Json;

namespace FoodForum_Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class UsersController : Controller
    {

        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        private IWebHostEnvironment hostingEnv;
        public UsersController(IConfiguration config, IWebHostEnvironment env, IUserRepository userRepo) {
            _userRepo = userRepo;
            _config = config;
            hostingEnv = env;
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
            var list = await _userRepo.GetMany(u => u.IsActive);
            if(list == null)
            {
                list = new List<User>();
            }
            if(search != null)
            {
                list = list.Where(x => x.Fullname.ToLower().Contains(search.ToLower()) 
                                    || x.Email.Contains(search.ToLower())
                                    || x.Username.ToLower().Contains(search.ToLower())
                                    || x.Role.ToString() == search.ToLower()).ToList();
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
                if(pageNumber.Value > 1)
                {
                    currentPos = (pageNumber.Value - 1) * pageSize.Value + 1;
                }
            }
            return View(new PagingViewModel<User>()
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
        public async Task<IActionResult> Create(UserModel user)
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
            var validObj = user.IsCreateModelValid();
            if(!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(user);
            }
            var existUsername = await _userRepo.GetFirst(u => u.Username == user.Username);
            if (existUsername != null)
            {
                TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại!";
                return View(user);
            }
            var existEmail = await _userRepo.GetFirst(u => u.Email == user.Email);
            if (existEmail != null)
            {
                TempData["ErrorMessage"] = "Email đã tồn tại!";
                return View(user);
            }
            string secretKey = _config["SecretKey"];
            User nUser = new User()
            {
                Email = user.Email,
                Fullname = user.Fullname,
                Role = user.Role,
                Username = user.Username,
                Bio = user.Bio,
                CreatedAt = DateTime.Now,
                PasswordHash = SecurityUtils.Hash(user.Password, secretKey),
                IsActive = true,
                IsLocked = false,
            };
            if (user.AvatarUrl != null)
            {
                var result = FileUtils.SaveImageFile(user.AvatarUrl, hostingEnv.WebRootPath, "avatars");
                if (result.StatusCode != 1)
                {
                    TempData["ErrorMessage"] = "Lưu ảnh lỗi!";
                    return View(user);
                }
                nUser.AvatarUrl = result.Message;
            }
            nUser = await _userRepo.Add(nUser);
            if (nUser == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(user);
            }
            TempData["SuccessMessage"] = "Tạo tài khoản thành công.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Update(long userId)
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
            var user = await _userRepo.GetFirst(u => u.UserId == userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã người dùng!";
                return RedirectToAction("Index");
            }
            return View(new UserModel()
            {
                UserId = user.UserId,
                Bio = user.Bio,
                Email = user.Email,
                Fullname = user.Fullname,
                Role = user.Role,
                Username = user.Username,
                Avatar = user.AvatarUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel user)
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
            if (user.UserId == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã người dùng!";
                return RedirectToAction("Index");
            }
            var validObj = user.IsUpdateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(user);
            }
            var userInDb = await _userRepo.GetFirst(u => u.UserId == user.UserId);
            if (userInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã người dùng!";
                return RedirectToAction("Index");
            }
            var existUsername = await _userRepo.GetFirst(u => u.UserId != userInDb.UserId && u.Username == user.Username);
            if (existUsername != null)
            {
                TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại!";
                return View(user);
            }
            var existEmail = await _userRepo.GetFirst(u => u.UserId != userInDb.UserId && u.Email == user.Email);
            if (existEmail != null)
            {
                TempData["ErrorMessage"] = "Email đã tồn tại!";
                return View(user);
            }
            if (user.AvatarUrl != null)
            {
                var resultMessage = FileUtils.SaveImageFile(user.AvatarUrl, hostingEnv.WebRootPath, "avatars");
                if (resultMessage.StatusCode != 1)
                {
                    TempData["ErrorMessage"] = "Lưu ảnh lỗi!";
                    return View(user);
                }
                FileUtils.DeleteFile(hostingEnv.WebRootPath + "//img//" + userInDb.AvatarUrl);
                userInDb.AvatarUrl = resultMessage.Message;
            }
            string secretKey = _config["SecretKey"];
            if (!string.IsNullOrEmpty(user.Password))
            {
                string newHashPass = SecurityUtils.Hash(user.Password, secretKey);
                if (newHashPass != userInDb.PasswordHash)
                {
                    userInDb.PasswordHash = newHashPass;
                }
            }
            if(user.Fullname != userInDb.Fullname)
            {
                userInDb.Fullname = user.Fullname;
            }
            if (user.Email != userInDb.Email)
            {
                userInDb.Email = user.Email;
            }
            if (user.Role != userInDb.Role)
            {
                userInDb.Role = user.Role;
            }
            if (user.Username != userInDb.Username)
            {
                userInDb.Username = user.Username;
            }
            if (user.Bio != userInDb.Bio)
            {
                userInDb.Bio = user.Bio;
            }
            var res = await _userRepo.Update(userInDb);
            if(!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(user);
            }
            TempData["SuccessMessage"] = "Cập nhật tài khoản thành công.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long userId)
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
            if(userId == curUser.UserId)
            {
                TempData["ErrorMessage"] = "Không thể xóa tài khoản đang sử dụng!";
                return RedirectToAction("Index");
            }
            var user = await _userRepo.GetFirst(u => u.UserId == userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            user.IsActive = false;
            var res = await _userRepo.Update(user);
            if(!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            FileUtils.DeleteFile(hostingEnv.WebRootPath + "//img//" + user.AvatarUrl);
            TempData["SuccessMessage"] = "Xóa tài khoản thành công.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Lock(long userId)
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
            if (userId == curUser.UserId)
            {
                TempData["ErrorMessage"] = "Không thể khóa tài khoản đang sử dụng!";
                return RedirectToAction("Index");
            }
            var user = await _userRepo.GetFirst(u => u.UserId == userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            user.IsLocked = !user.IsLocked;
            var res = await _userRepo.Update(user);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Index");
            }
            if(user.IsLocked)
            {
                TempData["SuccessMessage"] = "Khóa tài khoản thành công.";
            } else
            {
                TempData["SuccessMessage"] = "Mở khóa tài khoản thành công.";
            }
            return RedirectToAction("Index");
        }
    }
}
