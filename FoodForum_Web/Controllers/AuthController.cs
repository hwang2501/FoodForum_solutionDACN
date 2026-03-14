using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Models.Users;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace FoodForum_Web.Controllers
{
    public class AuthController : Controller
    {

        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment hostingEnv;
        private readonly ITokenLifeTimeRepository _tokenLifeTimeRepo;
        public AuthController(IWebHostEnvironment env, IConfiguration config, IUserRepository userRepo, ITokenLifeTimeRepository tokenLifeTimeRepo)
        {
            _userRepo = userRepo;
            _config = config;
            hostingEnv = env;
            _tokenLifeTimeRepo = tokenLifeTimeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ForgetPassword()
        {
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> ChangePass(string token)
        {
            string secretKey = _config["SecretKey"];
            var verifyToken = SecurityUtils.ValidateToken(token, secretKey);
            if (verifyToken == null)
            {
                TempData["ErrorMessage"] = "Token không tồn tại hoặc hết thời hạn sử dụng!";
                return RedirectToAction("Login");
            }
            var tokenLifeTime = await _tokenLifeTimeRepo.GetFirst(t => t.Token.Equals(token) && t.UsedTime == null);
            if (tokenLifeTime == null)
            {
                TempData["ErrorMessage"] = "Bạn đã thay đổi mật khẩu với yêu cầu này! Hãy tạo yêu cầu mới!";
                return RedirectToAction("ForgetPassword");
            }
            var emailClaim = verifyToken.Claims.FirstOrDefault(c => c.Type == "email");
            if(emailClaim == null)
            {
                TempData["ErrorMessage"] = "Dữ liệu của token không tồn tại!";
                return RedirectToAction("Login");
            }
            var forgetPassUser = await _userRepo.GetFirst(u => u.Email.ToLower() == emailClaim.Value.ToLower());
            if(forgetPassUser == null)
            {
                TempData["ErrorMessage"] = "Không tồn tại tài khoản sử dụng email này!";
                return RedirectToAction("Login");
            }
            ViewBag.token = token;
            return View(new ChangePasswordModel()
            {
                UserId = forgetPassUser.UserId,
                newPassword = "",
                verifyPassword = "",
            });
        }

        [HttpPost]
        public async Task<IActionResult> ChangePass(ChangePasswordModel model, string token)
        {
            ViewBag.token = token;
            var validObj = model.IsValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            var forgetPassUser = await _userRepo.GetFirst(u => u.UserId == model.UserId);
            if (forgetPassUser == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
                return View(model);
            }
            var tokenLifeTime = await _tokenLifeTimeRepo.GetFirst(t => t.Token.Equals(token));
            if(tokenLifeTime == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy token để thay đổi mật khẩu!";
                return View(model);
            }
            string secretKey = _config["SecretKey"];
            string passwordHash = SecurityUtils.Hash(model.newPassword, secretKey);
            forgetPassUser.PasswordHash = passwordHash;
            var res = await _userRepo.Update(forgetPassUser);
            if(!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            tokenLifeTime.UsedTime = DateTime.Now;
            res = await _tokenLifeTimeRepo.Update(tokenLifeTime);
            if(!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            TempData["SuccessMessage"] = "Thay đổi mật khẩu thành công.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordModel model)
        {
            var validObj = model.IsValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            var forgetPassUser = await _userRepo.GetFirst(u => u.Email.ToLower() == model.Email.ToLower());
            if (forgetPassUser == null)
            {
                TempData["ErrorMessage"] = "Không tồn tại tài khoản sử dụng email này!";
                return View(model);
            }
            string emailSender = _config["EmailSettings:EmailSender"];
            string emailPass = _config["EmailSettings:EmailSenderPass"];
            string callbackUrl = _config["EmailSettings:CallbackUrl"];
            string secretKey = _config["SecretKey"];
            DateTime expiredTime = DateTime.Now.AddHours(1);
            string token = SecurityUtils.CreateToken(new[] { new Claim("email", model.Email) }, secretKey, expiredTime);
            string url = $"{callbackUrl}/Auth/ChangePass?token={token}";
            string title = $"Xác thực đặt lại mật khẩu diễn đàn ẩm thực";
            string body = $"<!DOCTYPE html>\r\n<html lang=\"vi\">\r\n<head>\r\n    <meta charset=\"UTF-8\">\r\n    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">\r\n    <title>Xác thực đặt lại mật khẩu</title>\r\n</head>\r\n<body style=\"margin: 0; padding: 0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif; background-color: #f5f5f5;\">\r\n    <table role=\"presentation\" style=\"width: 100%; border-collapse: collapse; background-color: #f5f5f5;\">\r\n        <tr>\r\n            <td align=\"center\" style=\"padding: 40px 20px;\">\r\n                <table role=\"presentation\" style=\"max-width: 600px; width: 100%; border-collapse: collapse; background-color: #ffffff; border-radius: 12px; box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);\">\r\n                    \r\n                    <tr>\r\n                        <td style=\"padding: 40px 40px 30px; text-align: center; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); border-radius: 12px 12px 0 0;\">\r\n                            <h1 style=\"margin: 0; color: #ffffff; font-size: 28px; font-weight: 700; letter-spacing: -0.5px;\">\r\n                                🔐 Đặt lại mật khẩu\r\n                            </h1>\r\n                        </td>\r\n                    </tr>\r\n                    \r\n                     \r\n                    <tr>\r\n                        <td style=\"padding: 40px;\">\r\n                            <p style=\"margin: 0 0 20px; color: #333333; font-size: 16px; line-height: 1.6;\">\r\n                                Xin chào,\r\n                            </p>\r\n                            <p style=\"margin: 0 0 20px; color: #333333; font-size: 16px; line-height: 1.6;\">\r\n                                Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn. Nhấn vào nút bên dưới để tiếp tục:\r\n                            </p>\r\n                            \r\n                            \r\n                            <table role=\"presentation\" style=\"width: 100%; border-collapse: collapse; margin: 30px 0;\">\r\n                                <tr>\r\n                                    <td align=\"center\">\r\n                                        <a href=\"{url}\" style=\"display: inline-block; padding: 16px 48px; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: #ffffff; text-decoration: none; border-radius: 8px; font-size: 16px; font-weight: 600; box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4); transition: all 0.3s ease;\">\r\n                                            Xác thực & Đặt lại mật khẩu\r\n                                        </a>\r\n                                    </td>\r\n                                </tr>\r\n                            </table>\r\n                            \r\n                            \r\n                            <p style=\"margin: 30px 0 20px; color: #666666; font-size: 14px; line-height: 1.6; padding: 20px; background-color: #f8f9fa; border-radius: 8px; border-left: 4px solid #667eea;\">\r\n                                <strong>Hoặc copy link này vào trình duyệt:</strong><br>\r\n                                <a href=\"{url}\" style=\"color: #667eea; word-break: break-all; text-decoration: none;\">\r\n                                    {url}\r\n                                </a>\r\n                            </p>\r\n                            \r\n                          \r\n                            <div style=\"margin: 30px 0 0; padding: 20px; background-color: #fff3cd; border-radius: 8px; border-left: 4px solid #ffc107;\">\r\n                                <p style=\"margin: 0 0 10px; color: #856404; font-size: 14px; font-weight: 600;\">\r\n                                    ⚠️ Lưu ý bảo mật:\r\n                                </p>\r\n                                <ul style=\"margin: 0; padding-left: 20px; color: #856404; font-size: 14px; line-height: 1.6;\">\r\n                                    <li>Link này sẽ hết hạn sau <strong>{expiredTime.ToString("HH:mm - dd/MM/yyyy")}</strong></li>\r\n                                    <li>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này</li>\r\n                                    <li>Không chia sẻ link này với bất kỳ ai</li>\r\n                                </ul>\r\n                            </div>\r\n                        </td>\r\n                    </tr>\r\n   \r\n\r\n                    <tr>\r\n                        <td style=\"padding: 30px 40px; background-color: #f8f9fa; border-radius: 0 0 12px 12px; border-top: 1px solid #e9ecef;\">\r\n                            <p style=\"margin: 0 0 10px; color: #666666; font-size: 14px; line-height: 1.6; text-align: center;\">\r\n                                Cảm ơn bạn đã sử dụng dịch vụ của chúng tôi!\r\n                            </p>\r\n                            <p style=\"margin: 0; color: #999999; font-size: 12px; text-align: center;\">\r\n                                © 2025 Food Forum Website. All rights reserved.\r\n                            </p>\r\n                        </td>\r\n                    </tr>\r\n                </table>\r\n                \r\n                 Bottom Notice \r\n                <table role=\"presentation\" style=\"max-width: 600px; width: 100%; border-collapse: collapse; margin-top: 20px;\">\r\n                    <tr>\r\n                        <td style=\"padding: 0 20px;\">\r\n                            <p style=\"margin: 0; color: #999999; font-size: 12px; line-height: 1.6; text-align: center;\">\r\n                                Email này được gửi tự động, vui lòng không trả lời.<br>\r\n                                Nếu bạn cần hỗ trợ, vui lòng liên hệ: <a href=\"mailto:{emailSender}\" style=\"color: #667eea; text-decoration: none;\">{emailSender}</a>\r\n                            </p>\r\n                        </td>\r\n                    </tr>\r\n                </table>\r\n            </td>\r\n        </tr>\r\n    </table>\r\n</body>\r\n</html>";
            var res = await EmailUtils.SendEmail(emailSender, emailPass, model.Email, title, body);
            if(res > 0)
            {
                TempData["SuccessMessage"] = "Đã gửi mail thành công.";
                await _tokenLifeTimeRepo.Add(new TokenLifeTime()
                {
                    CreatedTime = DateTime.Now,
                    ExpiredTime = expiredTime,
                    Token = token,
                });
            } else
            {
                TempData["ErrorMessage"] = "Gửi mail không thành công!";
            }
            return View();
        }

        public async Task<IActionResult> Profile()
        {
            var curUser = ViewUtils.GetSessionUser(HttpContext);
            if (curUser == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login");
            }
            return View(new ProfileModel()
            {
                AvatarUrlString = curUser.AvatarUrl,
                Bio = curUser.Bio,
                Email = curUser.Email,
                Fullname = curUser.Fullname,
                Username = curUser.Username,
                UserId = curUser.UserId,
            });
        }

        [HttpPost]
        public async Task<IActionResult> ProfileUpdate(ProfileModel model)
        {
            var curUser = ViewUtils.GetSessionUser(HttpContext);
            if (curUser == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login");
            }
            var validObj = model.IsValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View("Profile", model);
            }
            if (curUser.Username != model.Username)
            {
                var existUsername = await _userRepo.GetFirst(u => u.UserId != curUser.UserId && u.Username == model.Username);
                if (existUsername != null)
                {
                    TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại!";
                    return View("Profile", model);
                }
                curUser.Username = model.Username;
            }
            if (curUser.Email != model.Email)
            {
                var existEmail = await _userRepo.GetFirst(u => u.UserId != curUser.UserId && u.Email == model.Email);
                if (existEmail != null)
                {
                    TempData["ErrorMessage"] = "Email đã tồn tại!";
                    return View("Profile", model);
                }
                curUser.Email = model.Email;
            }
            if (curUser.Fullname != model.Fullname)
            {
                curUser.Fullname = model.Fullname;
            }
            if (model.AvatarUrl != null)
            {
                var result = FileUtils.SaveImageFile(model.AvatarUrl, hostingEnv.WebRootPath, "avatars");
                if (result.StatusCode != 1)
                {
                    TempData["ErrorMessage"] = "Lưu ảnh lỗi!";
                    return View("Profile", model);
                }
                FileUtils.DeleteFile(hostingEnv.WebRootPath + "\\img\\" + curUser.AvatarUrl);
                curUser.AvatarUrl = result.Message;
            }
            if (curUser.Bio != model.Bio)
            {
                curUser.Bio = model.Bio;
            }
            if (model.NewPassword != null)
            {
                string secretKey = _config["SecretKey"];
                string newHashPass = SecurityUtils.Hash(model.NewPassword, secretKey);
                if (newHashPass != curUser.PasswordHash)
                {
                    curUser.PasswordHash = newHashPass;
                }
            }
            var res = await _userRepo.Update(curUser);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View("Profile", model);
            }
            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel user)
        {
            var validObj = user.IsValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(user);
            }
            string secretKey = _config["SecretKey"];
            string passwordHash = SecurityUtils.Hash(user.Password, secretKey);
            var loginUser = await _userRepo.GetFirst(u => (u.Username == user.UsernameOrEmail || u.Email == user.UsernameOrEmail) && u.PasswordHash == passwordHash && u.IsActive);
            if (loginUser == null)
            {
                TempData["ErrorMessage"] = "Tài khoản hoặc mật khẩu không đúng!";
                return View(user);
            }
            if (loginUser.IsLocked)
            {
                TempData["ErrorMessage"] = "Tài khoản đã bị khóa!";
                return View(user);
            }
            HttpContext.Session.SetString("USER", JsonSerializer.Serialize(loginUser));
            if(loginUser.Role == Role.Admin)
            {
                HttpContext.Session.SetString("CurrentMode", AdminMode.User.ToString());
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel register)
        {
            var validObj = register.IsCreateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(register);
            }
            var existUsername = await _userRepo.GetFirst(u => u.Username == register.Username);
            if (existUsername != null)
            {
                TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại!";
                return View(register);
            }
            var existEmail = await _userRepo.GetFirst(u => u.Email == register.Email);
            if (existEmail != null)
            {
                TempData["ErrorMessage"] = "Email đã tồn tại!";
                return View(register);
            }
            string secretKey = _config["SecretKey"];
            User nUser = new User()
            {
                Email = register.Email,
                Fullname = register.Fullname,
                Role = Role.User,
                Username = register.Username,
                Bio = "",
                CreatedAt = DateTime.Now,
                PasswordHash = SecurityUtils.Hash(register.Password, secretKey),
                IsActive = true,
                IsLocked = false,
            };
            if (register.AvatarUrl != null)
            {
                var result = FileUtils.SaveImageFile(register.AvatarUrl, hostingEnv.WebRootPath, "avatars");
                if (result.StatusCode != 1)
                {
                    TempData["ErrorMessage"] = "Lưu ảnh lỗi!";
                    return View(register);
                }
                nUser.AvatarUrl = result.Message;
            }
            nUser = await _userRepo.Add(nUser);
            if (nUser == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(register);
            }
            TempData["SuccessMessage"] = "Tạo tài khoản thành công.";
            return RedirectToAction("Login");
        }
    }
}
