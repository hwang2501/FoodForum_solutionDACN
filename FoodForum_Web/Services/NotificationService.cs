using BusinessObject.Models.Enum;
using BusinessObject.Models;
using System.Text;
using DataAccess.Repository;
using FoodForum_Web.Models.Notifications;
using FoodForum_Web.Utils;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;

namespace FoodForum_Web.Services
{
    public class NotificationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICommentRepository _commentRepo;
        private readonly IUserNotificationRepository _userNotiRepo;
        private readonly IAdminNotificationRepository _adminNotiRepo;
        private readonly IDiscussionRepository _discussionRepo;
        private readonly IRecipeRepository _recipeRepo;
        public NotificationService(IHttpContextAccessor httpContextAccessor, ICommentRepository commentRepo
            , IUserNotificationRepository userNotiRepo, IAdminNotificationRepository adminNotiRepo, IDiscussionRepository discussionRepo, IRecipeRepository recipeRepo) {
            _httpContextAccessor = httpContextAccessor;
            _commentRepo = commentRepo;
            _userNotiRepo = userNotiRepo;
            _adminNotiRepo = adminNotiRepo;
            _discussionRepo = discussionRepo;
            _recipeRepo = recipeRepo;
        }

        public async Task<NotificationPageModel> GetNotifications(User curUser, int? filter = 0, int? pageSize = 10)
        {
            string? mode = _httpContextAccessor.HttpContext?.Session.GetString("CurrentMode");
            int totalCount = 0;
            int totalNotReadCount = 0;
            int newCount = 0;
            var list = new List<NotificationModel>();
            string[] includes = { "Notification" };
            if (curUser.Role == Role.Admin && mode != null && mode == AdminMode.Admin.ToString())
            {
                var adminNotiList = await _adminNotiRepo.GetMany(includeProperties: includes);
                if (!adminNotiList.IsNullOrEmpty())
                {
                    adminNotiList = adminNotiList.OrderByDescending(n => n.CreatedAt);
                    list = adminNotiList.Select(n => new NotificationModel()
                    {
                        ActorId = n.Notification.ActorId,
                        CreatedAt = n.CreatedAt,
                        IsRead = n.IsRead,
                        NotiEventId = n.NotiEventId,
                        TargetId = n.Notification.TargetId,
                        Target = n.Notification.Target,
                        Type = n.Notification.Type,
                        Message = GetNotificationMessage(curUser, n.Notification),
                        SelectedUrl = GetNotificationUrl(n),
                        IconDiv = GetNotificationIcon(n.Notification),
                        UserNotiId = n.AdminNotiId,
                    }).ToList();
                }
            }
            else
            {
                var userNotiList = await _userNotiRepo.GetMany(n => n.UserId == curUser.UserId, includeProperties: includes);
                if (!userNotiList.IsNullOrEmpty())
                {
                    userNotiList = userNotiList.OrderByDescending(n => n.Notification.CreatedAt);
                    list = userNotiList.Select(n => new NotificationModel()
                    {
                        ActorId = n.Notification.ActorId,
                        CreatedAt = n.Notification.CreatedAt,
                        IsRead = n.IsRead,
                        NotiEventId = n.NotiEventId,
                        TargetId = n.Notification.TargetId,
                        Target = n.Notification.Target,
                        Type = n.Notification.Type,
                        Message = GetNotificationMessage(curUser, n.Notification, curUser.Role == Role.Admin ? Role.User : null),
                        SelectedUrl = GetNotificationUrl(n),
                        IconDiv = GetNotificationIcon(n.Notification),
                        UserNotiId = n.UserNotiId,
                    }).ToList();
                }
            }
            if (!list.IsNullOrEmpty())
            {
                totalCount = list.Count;
                totalNotReadCount = list.Count(n => !n.IsRead);
                newCount = list.Count(n => n.CreatedAt >= DateTime.Now.Date && !n.IsRead);
                if (filter != null && filter != 0)
                {
                    switch (filter)
                    {
                        case 1:
                            list = list.Where(n => !n.IsRead).ToList();
                            break;
                    }
                }
                if (pageSize != null)
                {
                    list = list.Take(pageSize.Value).ToList();
                }
            }
            return new NotificationPageModel()
            {
                List = list,
                TotalCount = totalCount,
                TotalNotReadCount = totalNotReadCount,
                NewCount = newCount,
                PageSize = pageSize,
                Filter = filter,
            };
        }

        public string GetNotificationIcon(NotificationEvent notification, User? createdUser = null)
        {
            StringBuilder sb = new StringBuilder();
            switch (notification.Type)
            {
                case NotificationType.Comment:
                    sb.AppendLine("<div class=\"notif-icon notif-success\">");
                    sb.AppendLine("<i class=\"fa fa-comment\"></i> ");
                    sb.Append("</div>");
                    break;
                case NotificationType.Create:
                    sb.AppendLine("<div class=\"notif-icon notif-primary\">");
                    sb.AppendLine("<i class=\"fas fa-plus\"></i> ");
                    sb.Append("</div>");
                    break;
                case NotificationType.Update:
                    sb.AppendLine("<div class=\"notif-icon notif-primary\">");
                    sb.AppendLine("<i class=\"fas fa-edit\"></i> ");
                    sb.Append("</div>");
                    break;
                case NotificationType.Deny:
                    sb.AppendLine("<div class=\"notif-icon notif-danger\">");
                    sb.AppendLine("<i class=\"fas fa-ban\"></i> ");
                    sb.Append("</div>");
                    break;
                case NotificationType.Follow:
                    sb.AppendLine("<div class=\"notif-img\">");
                    if (createdUser != null && !string.IsNullOrEmpty(createdUser.AvatarUrl))
                    {
                        sb.AppendLine($"<img src=\"{createdUser.AvatarUrl}\" alt=\"Img Profile\" />");
                    }
                    else
                    {
                        sb.AppendLine("<img src=\"/img/jm_denis.jpg\" alt=\"Img Profile\" />");
                    }
                    sb.Append("</div>");
                    break;
                case NotificationType.Favorite:
                    sb.AppendLine("<div class=\"notif-icon notif-danger\">");
                    sb.AppendLine("<i class=\"fa fa-heart\"></i>");
                    sb.Append("</div>");
                    break;
            }
            return sb.ToString().Trim();
        }

        public string GetNotificationMessage(User user, NotificationEvent notification, Role? messageAsRole = null)
        {
            StringBuilder sb = new StringBuilder();
            if (messageAsRole == null)
            {
                messageAsRole = user.Role;
            }
            switch (notification.Type)
            {
                case NotificationType.Comment:
                    switch (notification.Target)
                    {
                        case NotificationTarget.Discussion:
                            sb.AppendLine(messageAsRole == Role.Admin ? "Có bình luận mới cần duyệt" : "Có bình luận mới của bài viết");
                            break;
                        case NotificationTarget.Recipe:
                            sb.AppendLine(messageAsRole == Role.Admin ? "Có bình luận mới cần duyệt" : "Có bình luận mới của công thức");
                            break;
                    }
                    break;
                case NotificationType.Create:
                    switch (notification.Target)
                    {
                        case NotificationTarget.Discussion:
                            sb.AppendLine(messageAsRole == Role.Admin ? "Bài viết mới cần duyệt" : "Bài việt mới đã được duyệt thành công");
                            break;
                        case NotificationTarget.Recipe:
                            sb.AppendLine(messageAsRole == Role.Admin ? "Công thức mới cần duyệt" : "Công thức mới đã được duyệt thành công");
                            break;
                    }
                    break;
                case NotificationType.Update:
                    switch (notification.Target)
                    {
                        case NotificationTarget.Discussion:
                            var discussion = _discussionRepo.GetFirst(d => d.DiscussionId == notification.TargetId && d.UserId == user.UserId).Result;
                            sb.AppendLine(messageAsRole == Role.Admin ? "Bài viết chỉnh sửa cần duyệt" : discussion != null ? "Bài viết của bạn đã được duyệt" : "Bài viết đã có thay đổi");
                            break;
                        case NotificationTarget.Recipe:
                            var recipe = _recipeRepo.GetFirst(r => r.RecipeId == notification.TargetId && r.UserId == user.UserId).Result;
                            sb.AppendLine(messageAsRole == Role.Admin ? "Công thức chỉnh sửa cần duyệt" : recipe != null ? "Công thức của bạn đã được duyệt" : "Công thức đã có thay đổi");
                            break;
                    }
                    break;
                case NotificationType.Deny:
                    switch (notification.Target)
                    {
                        case NotificationTarget.Discussion:
                            sb.AppendLine("Bài viết của bạn đã bị từ chối");
                            break;
                        case NotificationTarget.Recipe:
                            sb.AppendLine("Công thức của bạn đã bị từ chối");
                            break;
                        case NotificationTarget.DiscussionComment:
                            sb.AppendLine("Bình luận của bạn đã bị từ chối");
                            break;
                        case NotificationTarget.RecipeComment:
                            sb.AppendLine("Đánh giá của bạn đã bị từ chối");
                            break;
                    }
                    break;
                case NotificationType.Follow:
                    switch (notification.Target)
                    {
                        case NotificationTarget.User:
                            sb.AppendLine($"Có người mới theo dõi bạn");
                            break;
                    }
                    break;
                case NotificationType.Favorite:
                    switch (notification.Target)
                    {
                        case NotificationTarget.Recipe:
                            sb.AppendLine($"Có người yêu thích công thức của bạn");
                            break;
                    }
                    break;
            }
            return sb.ToString().Trim();
        }

        public string GetNotificationUrl<T>(T notification)
        {
            StringBuilder sb = new StringBuilder();
            switch (notification)
            {
                case AdminNotification admin:
                    switch (admin.Notification.Type)
                    {
                        case NotificationType.Comment:
                            switch (admin.Notification.Target)
                            {
                                case NotificationTarget.Discussion:
                                    sb.AppendLine($"/Admin/Comments/Discussion?discussionId={admin.Notification.TargetId}");
                                    break;
                                case NotificationTarget.Recipe:
                                    sb.AppendLine($"/Admin/Comments/Recipe?recipeId={admin.Notification.TargetId}");
                                    break;
                            }
                            break;
                        case NotificationType.Create:
                        case NotificationType.Update:
                            switch (admin.Notification.Target)
                            {
                                case NotificationTarget.Discussion:
                                    sb.AppendLine($"/Admin/Discussions/Detail?discussionId={admin.Notification.TargetId}");
                                    break;
                                case NotificationTarget.Recipe:
                                    sb.AppendLine($"/Admin/Recipes/Detail?recipeId={admin.Notification.TargetId}");
                                    break;
                            }
                            break;
                        default:
                            sb.AppendLine("#");
                            break;
                    }
                    break;
                case UserNotification user:
                    switch (user.Notification.Type)
                    {
                        case NotificationType.Create:
                        case NotificationType.Update:
                        case NotificationType.Comment:
                            switch (user.Notification.Target)
                            {
                                case NotificationTarget.Discussion:
                                    sb.AppendLine($"/Discussion/Detail?discussionId={user.Notification.TargetId}");
                                    break;
                                case NotificationTarget.Recipe:
                                    sb.AppendLine($"/Recipe/Detail?recipeId={user.Notification.TargetId}");
                                    break;
                            }
                            break;
                        case NotificationType.Follow:
                        case NotificationType.Favorite:
                            switch (user.Notification.Target)
                            {
                                case NotificationTarget.User:
                                    sb.AppendLine($"/Profile/Detail?userId={user.Notification.ActorId}");
                                    break;
                                case NotificationTarget.Recipe:
                                    sb.AppendLine($"/Profile/Detail?userId={user.Notification.ActorId}");
                                    break;
                            }
                            break;
                        case NotificationType.Deny:
                            switch (user.Notification.Target)
                            {
                                case NotificationTarget.Discussion:
                                    sb.AppendLine($"/Discussion/Detail?discussionId={user.Notification.TargetId}");
                                    break;
                                case NotificationTarget.Recipe:
                                    sb.AppendLine($"/Recipe/Detail?recipeId={user.Notification.TargetId}");
                                    break;
                                case NotificationTarget.DiscussionComment:
                                    var comment = _commentRepo.GetFirst(c => c.CommentId == user.Notification.TargetId).Result;
                                    if(comment == null)
                                    {
                                        sb.AppendLine("#");
                                        break;
                                    }
                                    sb.AppendLine($"/Discussion/Detail?discussionId={comment.DiscussionId}");
                                    break;
                                case NotificationTarget.RecipeComment:
                                    comment = _commentRepo.GetFirst(c => c.CommentId == user.Notification.TargetId).Result;
                                    if (comment == null)
                                    {
                                        sb.AppendLine("#");
                                        break;
                                    }
                                    sb.AppendLine($"/Recipe/Detail?recipeId={comment.RecipeId}");
                                    break;
                            }
                            break;
                        default:
                            sb.AppendLine("#");
                            break;
                    }
                    break;
                default:
                    sb.AppendLine("#");
                    break;
            }
            return sb.ToString().Trim();
        }
    }
}
