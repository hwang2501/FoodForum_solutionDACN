using BusinessObject.Models;
using BusinessObject.Models.Enum;
using DataAccess.Repository;
using FoodForum_Web.Hubs;
using FoodForum_Web.Models.Recipes;
using FoodForum_Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Text.Json;

namespace FoodForum_Web.Controllers
{
    public class RecipeController : Controller
    {
        private readonly IRecipeRepository _recipeRepo;
        private readonly IRecipeTypeRepository _recipeTypeRepo;
        private readonly IWebHostEnvironment hostingEnv;
        private readonly ICommentRepository _commentRepo;
        private readonly IRatingRepository _ratingRepo;
        private readonly IUserRepository _userRepo;
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly IGalleryRecipeRepository _galleryRecipeRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IHubContext<NotificationHub> _notifHub;

        public RecipeController(IWebHostEnvironment env, IRecipeRepository recipeRepo
            , IRecipeTypeRepository recipeTypeRepo, ICommentRepository commentRepo
            , IRatingRepository ratingRepo, IUserRepository userRepo, IFavoriteRepository favoriteRepo
            , IGalleryRecipeRepository galleryRecipeRepo, INotificationRepository notificationRepo, IHubContext<NotificationHub> notifHub)
        {
            _recipeRepo = recipeRepo;
            _recipeTypeRepo = recipeTypeRepo;
            hostingEnv = env;
            _commentRepo = commentRepo;
            _ratingRepo = ratingRepo;
            _userRepo = userRepo;
            _favoriteRepo = favoriteRepo;
            _galleryRecipeRepo = galleryRecipeRepo;
            _notificationRepo = notificationRepo;
            _notifHub = notifHub;
        }

        public async Task<IActionResult> Index(string? search, long[]? types, int? difficulty, int? cookingTime, 
            int? prepareTime, int? cookingTimeFrom, int? cookingTimeTo, int? prepareTimeFrom, int? prepareTimeTo)
        {
            string[] includes = { "Recipes" };
            var list = await _recipeTypeRepo.GetMany(rt => rt.IsActive, includeProperties: includes);
            var typeOnly = list.Select(rt => new RecipeType()
            {
                IsActive = rt.IsActive,
                RecipeTypeId = rt.RecipeTypeId,
                Title = rt.Title,
            });
            if(list == null)
            {
                list = new List<RecipeType>();
            } else
            {
                if (!types.IsNullOrEmpty())
                {
                    if (!types.Contains(-1))
                    {
                        list = list.Where(rt => types.Contains(rt.RecipeTypeId));
                    }
                }
                foreach (var rt in list)
                {
                    if(rt.Recipes.IsNullOrEmpty())
                    {
                        continue;
                    }
                    if (search != null)
                    {
                        rt.Recipes = rt.Recipes.Where(r => VietnameseHelper.ContainsIgnoreVietnamese(r.Title, search) || VietnameseHelper.ContainsIgnoreVietnamese(r.Ingredients, search)).ToList();
                    }
                    if(difficulty != null && difficulty != -1)
                    {
                        rt.Recipes = rt.Recipes.Where(r => (int)r.Difficulty == difficulty.Value).ToList();
                    }
                    if(cookingTimeFrom != null && cookingTimeTo != null &&
                        cookingTimeFrom <= cookingTimeTo)
                    {
                        rt.Recipes = rt.Recipes.Where(r => r.CookingMinutes >= cookingTimeFrom && r.CookingMinutes <= cookingTimeTo).ToList();
                    } else if (cookingTime != null && cookingTime != -1)
                    {
                        switch (cookingTime)
                        {
                            case 1:
                                rt.Recipes = rt.Recipes.Where(r => r.CookingMinutes <= 15).ToList();
                                break;
                            case 2:
                                rt.Recipes = rt.Recipes.Where(r => r.CookingMinutes >= 15 && r.CookingMinutes <= 30).ToList();
                                break;
                            case 3:
                                rt.Recipes = rt.Recipes.Where(r => r.CookingMinutes >= 30 && r.CookingMinutes <= 60).ToList();
                                break;
                            case 4:
                                rt.Recipes = rt.Recipes.Where(r => r.CookingMinutes >= 60).ToList();
                                break;
                        }
                    }
                    if(prepareTimeFrom != null && prepareTimeTo != null &&
                        prepareTimeFrom <= prepareTimeTo)
                    {
                        rt.Recipes = rt.Recipes.Where(r => r.PreparationMinutes >= prepareTimeFrom && r.PreparationMinutes <= prepareTimeTo).ToList();
                    } else if (prepareTime != null && prepareTime != -1)
                    {
                        switch (prepareTime)
                        {
                            case 1:
                                rt.Recipes = rt.Recipes.Where(r => r.PreparationMinutes <= 15).ToList();
                                break;
                            case 2:
                                rt.Recipes = rt.Recipes.Where(r => r.PreparationMinutes >= 15 && r.PreparationMinutes <= 30).ToList();
                                break;
                            case 3:
                                rt.Recipes = rt.Recipes.Where(r => r.PreparationMinutes >= 30 && r.PreparationMinutes <= 60).ToList();
                                break;
                            case 4:
                                rt.Recipes = rt.Recipes.Where(r => r.PreparationMinutes >= 60).ToList();
                                break;
                        }
                    }
                    rt.Recipes = rt.Recipes.OrderByDescending(x => x.UpdatedAt).ThenByDescending(x => x.CreatedAt).ToList();
                    rt.Recipes = rt.Recipes.Where(r => r.Status == CensorshipStatus.Censored).ToList();
                }
                list = list.Where(rt => rt.Recipes != null && rt.Recipes.Count > 0);
            }
            return View(new IndexViewModel()
            {
                List = list,
                RecipeTypes = typeOnly,
                search = search,
                types = types,
                cookingTime = cookingTime,
                difficulty = difficulty,
                cookingTimeFrom = cookingTimeFrom,
                cookingTimeTo = cookingTimeTo,
                prepareTime = prepareTime,
                prepareTimeFrom = prepareTimeFrom,
                prepareTimeTo = prepareTimeTo,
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
            var recipeTypes = await _recipeTypeRepo.GetMany(rt => rt.IsActive);
            ViewBag.Types = recipeTypes.Select(t => new SelectListItem { Value = t.RecipeTypeId.ToString(), Text = t.Title }).ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RecipeModel model)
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
            var recipeTypes = await _recipeTypeRepo.GetMany(rt => rt.IsActive);
            ViewBag.Types = recipeTypes.Select(t => new SelectListItem { Value = t.RecipeTypeId.ToString(), Text = t.Title }).ToList();
            var validObj = model.IsCreateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            string? videoId = null;
            if (model.VideoUrl != null)
            {
                if (model.VideoUrl.Contains("https://www.youtube.com/watch?v="))
                {
                    videoId = model.VideoUrl.Replace("https://www.youtube.com/watch?v=", "").Split("&")[0];
                }
                else if (model.VideoUrl.Contains("www.youtube.com/watch?v="))
                {
                    videoId = model.VideoUrl.Replace("www.youtube.com/watch?v=", "").Split("&")[0];
                }
                else if (model.VideoUrl.Contains("https://youtu.be/"))
                {
                    videoId = model.VideoUrl.Replace("https://youtu.be/", "").Split("?")[0];
                }
            }
            string instructionsEncode = WebUtility.HtmlEncode(model.Instructions);
            string ingredientsEncode = WebUtility.HtmlEncode(model.Ingredients);
            var nRecipe = new Recipe
            {
                Title = model.Title,
                Description = model.Description,
                Instructions = instructionsEncode,
                Ingredients = ingredientsEncode,
                CookingMinutes = model.CookingMinutes,
                PreparationMinutes = model.PreparationMinutes,
                Servings = model.Servings,
                Difficulty = model.Difficulty,
                RecipeTypeId = model.RecipeTypeId,
                UserId = curUser.UserId,
                VideoUrl = videoId,
                AverageRating = 0,
                CommentCount = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Status = CensorshipStatus.Pending
            };
            List<string> imageUploadedPaths = new List<string>();
            if (model.ImageUrl != null && model.ImageUrl.Length > 0)
            {
                foreach(var url in model.ImageUrl)
                {
                    var result = FileUtils.SaveImageFile(url, hostingEnv.WebRootPath, "recipes");
                    if (result.StatusCode != 1)
                    {
                        continue;
                    }
                    imageUploadedPaths.Add(result.Message);
                }
                if (imageUploadedPaths.Count > 0) {
                    nRecipe.ImageUrl = imageUploadedPaths[model.BannerIndex];
                }
            }
            string successMessage = "Thêm công thức mới thành công hãy đợi xét duyệt.";
            if (curUser.Role == Role.Admin)
            {
                nRecipe.Status = CensorshipStatus.Censored;
                successMessage = "Thêm công thức mới thành công.";
            }
            nRecipe = await _recipeRepo.Add(nRecipe);
            if(nRecipe == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            if (imageUploadedPaths.Count > 0)
            {
                var galleryRecipes = imageUploadedPaths.Select(path => new GalleryRecipe()
                {
                    ImageUrl = path,
                    RecipeId = nRecipe.RecipeId,
                });
                await _galleryRecipeRepo.AddRange(galleryRecipes);
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Create, NotificationTarget.Recipe, curUser.UserId, nRecipe.RecipeId, curUser.Role == Role.Admin);
            if(notifResult.Item1 > 0)
            {
                await _notifHub.Clients.Group(Role.Admin.ToString()).SendAsync("ReceiveNotification");
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = successMessage;
            return RedirectToAction("Detail", new { recipeId = nRecipe.RecipeId});
        }

        [HttpGet]
        public async Task<IActionResult> Update(long recipeId)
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
            string[] includes = { "Galleries" };
            var recipeInDb = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId, includes);
            if (recipeInDb == null) {
                TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var recipeTypes = await _recipeTypeRepo.GetMany(rt => rt.IsActive);
            ViewBag.Types = recipeTypes.Select(t => new SelectListItem { Value = t.RecipeTypeId.ToString(), Text = t.Title }).ToList();
            var bannerIndex = 0;
            if(!recipeInDb.Galleries.IsNullOrEmpty())
            {
                for(int i = 0; i < recipeInDb.Galleries.Count; i++)
                {
                    var image = recipeInDb.Galleries[i];
                    if(image.ImageUrl == recipeInDb.ImageUrl)
                    {
                        bannerIndex = i;
                        break;
                    }
                }
            }
            return View(new RecipeModel()
            {
                RecipeId = recipeId,
                Title = recipeInDb.Title,
                Description = recipeInDb.Description,
                Instructions = recipeInDb.Instructions,
                Ingredients = recipeInDb.Ingredients,
                CookingMinutes = recipeInDb.CookingMinutes,
                PreparationMinutes = recipeInDb.PreparationMinutes,
                Servings = recipeInDb.Servings,
                Difficulty = recipeInDb.Difficulty,
                RecipeTypeId = recipeInDb.RecipeTypeId,
                VideoUrl = recipeInDb.VideoUrl,
                BannerIndex = bannerIndex,
                Galleries = recipeInDb.Galleries?.Select(g => new GalleryRecipe()
                {
                    RecipeId = g.RecipeId,
                    ImageUrl = g.ImageUrl,
                    GalleryRecipeId = g.GalleryRecipeId,
                }).ToList()
            });
        }
        [HttpPost]
        public async Task<IActionResult> Update(RecipeModel model)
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
            var recipeTypes = await _recipeTypeRepo.GetMany(rt => rt.IsActive);
            ViewBag.Types = recipeTypes.Select(t => new SelectListItem { Value = t.RecipeTypeId.ToString(), Text = t.Title }).ToList();
            var validObj = model.IsUpdateModelValid();
            if (!validObj.Item1)
            {
                TempData["ErrorMessage"] = validObj.Item2;
                return View(model);
            }
            string[] includes = { "Galleries" };
            var recipeInDb = await _recipeRepo.GetFirst(r => r.RecipeId == model.RecipeId, includes);
            if (recipeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                return RedirectToAction("Detail", new { recipeId = model.RecipeId });
            }
            if(model.Title != recipeInDb.Title)
            {
                recipeInDb.Title = model.Title;
            }
            if (model.Description != recipeInDb.Description)
            {
                recipeInDb.Description = model.Description;
            }
            string instructionsEncode = WebUtility.HtmlEncode(model.Instructions);
            string ingredientsEncode = WebUtility.HtmlEncode(model.Ingredients);
            if (instructionsEncode != recipeInDb.Instructions)
            {
                recipeInDb.Instructions = instructionsEncode;
            }
            if (ingredientsEncode != recipeInDb.Ingredients)
            {
                recipeInDb.Ingredients = ingredientsEncode;
            }
            if (model.CookingMinutes != recipeInDb.CookingMinutes)
            {
                recipeInDb.CookingMinutes = model.CookingMinutes;
            }
            if (model.PreparationMinutes != recipeInDb.PreparationMinutes)
            {
                recipeInDb.PreparationMinutes = model.PreparationMinutes;
            }
            if (model.Servings != recipeInDb.Servings)
            {
                recipeInDb.Servings = model.Servings;
            }
            if (model.Difficulty != recipeInDb.Difficulty)
            {
                recipeInDb.Difficulty = model.Difficulty;
            }
            if (model.RecipeTypeId != recipeInDb.RecipeTypeId)
            {
                recipeInDb.RecipeTypeId = model.RecipeTypeId;
            }
            if(model.VideoUrl != null && model.VideoUrl != recipeInDb.VideoUrl)
            {
                string videoId = "";
                if (model.VideoUrl.Contains("https://www.youtube.com/watch?v="))
                {
                    videoId = model.VideoUrl.Replace("https://www.youtube.com/watch?v=", "").Split("&")[0];
                }
                else if (model.VideoUrl.Contains("www.youtube.com/watch?v="))
                {
                    videoId = model.VideoUrl.Replace("www.youtube.com/watch?v=", "").Split("&")[0];
                }
                else if (model.VideoUrl.Contains("https://youtu.be/"))
                {
                    videoId = model.VideoUrl.Replace("https://youtu.be/", "").Split("?")[0];
                }
                if(!string.IsNullOrEmpty(videoId))
                {
                    recipeInDb.VideoUrl = videoId;
                }
            } else
            {
                recipeInDb.VideoUrl = null;
            }
            List<string> imageUploadedPaths = new List<string>();
            if (model.ImageUrl != null && model.ImageUrl.Length > 0)
            {
                foreach (var url in model.ImageUrl)
                {
                    var result = FileUtils.SaveImageFile(url, hostingEnv.WebRootPath, "recipes");
                    if (result.StatusCode != 1)
                    {
                        continue;
                    }
                    imageUploadedPaths.Add(result.Message);
                }
                if (imageUploadedPaths.Count > 0)
                {
                    FileUtils.DeleteFile(hostingEnv.WebRootPath + "//img//" + recipeInDb.ImageUrl);
                    recipeInDb.ImageUrl = imageUploadedPaths[model.BannerIndex];
                }
            }
            recipeInDb.Status = CensorshipStatus.Pending;
            string successMessage = "Chỉnh sửa thành công hãy đợi xét duyệt.";
            if (curUser.Role == Role.Admin)
            {
                recipeInDb.Status = CensorshipStatus.Censored;
                successMessage = "Chỉnh sửa thành công.";
            }
            recipeInDb.UpdatedAt = DateTime.Now;
            var res = await _recipeRepo.Update(recipeInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return View(model);
            }
            if (imageUploadedPaths.Count > 0)
            {
                if (!recipeInDb.Galleries.IsNullOrEmpty())
                {
                    foreach (var gallery in recipeInDb.Galleries)
                    {
                        FileUtils.DeleteFile(hostingEnv.WebRootPath + "//img//" + gallery.ImageUrl);
                    }
                    await _galleryRecipeRepo.DeleteRange(recipeInDb.Galleries);
                }
                var galleryRecipes = imageUploadedPaths.Select(path => new GalleryRecipe()
                {
                    ImageUrl = path,
                    RecipeId = recipeInDb.RecipeId,
                });
                await _galleryRecipeRepo.AddRange(galleryRecipes);
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Update, NotificationTarget.Recipe, curUser.UserId, recipeInDb.RecipeId, curUser.Role == Role.Admin);
            if (notifResult.Item1 > 0)
            {
                await _notifHub.Clients.Group(Role.Admin.ToString()).SendAsync("ReceiveNotification");
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = successMessage;
            return RedirectToAction("Detail", new { recipeId = recipeInDb.RecipeId });
        }

        public async Task<IActionResult> Detail(long recipeId)
        {
            string[] includes = { "Ratings", "User", "Galleries" };
            var recipe = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId, includeProperties: includes);
            if (recipe == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức!";
                return RedirectToAction("Index");
            }
            if(recipe.Ratings != null && recipe.Ratings.Count() > 0)
            {
                foreach(var rating in recipe.Ratings)
                {
                    rating.Comment = await _commentRepo.GetFirst(c => c.CommentId == rating.CommentId && c.Status == CensorshipStatus.Censored);
                    if (rating.Comment != null)
                    {
                        rating.User = await _userRepo.GetFirst(u => u.UserId == rating.UserId);
                    }
                }
                recipe.Ratings = recipe.Ratings.Where(r => r.Comment != null && r.User != null).ToList();
            }
            bool isFavorite = false;
            User curUser = ViewUtils.GetSessionUser(HttpContext);
            if(curUser != null)
            {
                var existFavorite = await _favoriteRepo.GetFirst(f => f.UserId == curUser.UserId && f.RecipeId == recipe.RecipeId);
                if(existFavorite != null)
                {
                    isFavorite = true;
                }
            }
            return View(new RecipeDetailModel()
            {
                Recipe = recipe,
                IsFavorite = isFavorite,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Evaluate(long recipeId, int rating, string reviewContent)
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
            if (rating < 1 || rating > 5 || string.IsNullOrEmpty(reviewContent))
            {
                TempData["ErrorMessage"] = "Đánh giá không hợp lệ!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var recipeInDb = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
            if(recipeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức nấu ăn!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var nComment = new Comment()
            {
                Content = reviewContent,
                CreatedAt = DateTime.Now,
                RecipeId = recipeId,
                UserId = curUser.UserId,
                Status = CensorshipStatus.Pending
            };
            string successMessage = "Gửi đánh giá thành công hãy đợi xét duyệt.";
            if (curUser.Role == Role.Admin)
            {
                nComment.Status = CensorshipStatus.Censored;
                successMessage = "Gửi đánh giá thành công.";
            }
            nComment = await _commentRepo.Add(nComment);
            if (nComment == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var nRating = new Rating()
            {
                CreatedAt = DateTime.Now,
                RecipeId = recipeId,
                Score = (RatingScore)rating,
                UserId = curUser.UserId,
            };
            nRating.CommentId = nComment.CommentId;
            nRating = await _ratingRepo.Add(nRating);
            if (nRating == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Comment, NotificationTarget.Recipe, curUser.UserId, recipeId, curUser.Role == Role.Admin);
            if (notifResult.Item1 > 0)
            {
                await _notifHub.Clients.Group(Role.Admin.ToString()).SendAsync("ReceiveNotification");
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = successMessage;
            return RedirectToAction("Detail", new { recipeId = recipeId });
        }

        [HttpGet]
        public async Task<IActionResult> Favorite(long recipeId)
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
            var recipeInDb = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
            if (recipeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức nấu ăn!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var favoriteInDb = await _favoriteRepo.GetFirst(f => f.RecipeId == recipeId && f.UserId == curUser.UserId);
            if (favoriteInDb != null)
            {
                TempData["ErrorMessage"] = "Công thức đã có trong danh sách yêu thích!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var nFavorite = new Favorite()
            {
                RecipeId = recipeId,
                UserId = curUser.UserId,
                CreatedAt = DateTime.Now,
            };
            nFavorite = await _favoriteRepo.Add(nFavorite);
            if (nFavorite == null)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var notifResult = await _notificationRepo.CreateNotification(NotificationType.Favorite, NotificationTarget.Recipe, curUser.UserId, recipeId, curUser.Role == Role.Admin);
            if (notifResult.Item1 > 0)
            {
                foreach (var userId in notifResult.Item3)
                {
                    await _notifHub.Clients.Groups($"user-{userId}").SendAsync("ReceiveNotification");
                }
            }
            TempData["SuccessMessage"] = "Thêm vào danh sách yêu thích thành công.";
            return RedirectToAction("Detail", new { recipeId = recipeId });
        }

        [HttpGet]
        public async Task<IActionResult> UnFavorite(long recipeId)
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
            var recipeInDb = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
            if (recipeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức nấu ăn!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var favoriteInDb = await _favoriteRepo.GetFirst(f => f.RecipeId == recipeId && f.UserId == curUser.UserId);
            if (favoriteInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức trong danh sách yêu thích!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            var res = await _favoriteRepo.Delete(favoriteInDb);
            if (!res)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối cơ sở dữ liệu!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            TempData["SuccessMessage"] = "Bỏ yêu thích thành công.";
            return RedirectToAction("Detail", new { recipeId = recipeId });
        }

        [HttpGet]
        public async Task<IActionResult> Export(long recipeId, string exportFile)
        {
            var recipeInDb = await _recipeRepo.GetFirst(r => r.RecipeId == recipeId);
            if (recipeInDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công thức nấu ăn!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            if(exportFile.ToLower() != "pdf")
            {
                TempData["ErrorMessage"] = "Chỉ có thể export file pdf!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
            string fontPath = $"{hostingEnv.WebRootPath}\\fonts";
            string boldFont = Path.Combine(fontPath, "vnfontsbold.ttf");
            string normalFont = Path.Combine(fontPath, "vnfontsregular.ttf");
            try
            {
                var exporter = new RecipePdfExporter();
                byte[]? pdf = exporter.GenerateRecipePdf(recipeInDb, hostingEnv.WebRootPath, normalFont, boldFont);
                if (pdf == null)
                {
                    TempData["ErrorMessage"] = "Lỗi không load được font!";
                    return RedirectToAction("Detail", new { recipeId = recipeId });
                }
                return File(pdf, "application/pdf", $"{recipeInDb.Title}.pdf");
            } catch(Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.ToString()}!";
                return RedirectToAction("Detail", new { recipeId = recipeId });
            }
        }
    }
}
