using BusinessObject;
using BusinessObject.Models;
using BusinessObject.Models.Enum;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;

namespace DataAccess.Repository.Implements
{
    public class NotificationRepository : GenericRepository<NotificationEvent>, INotificationRepository
    {
        private DbSet<UserNotification> _userNotiEntities;
        private DbSet<AdminNotification> _adminNotiEntities;
        private DbSet<Recipe> _recipeEntities;
        private DbSet<Discussion> _discussionEntities;
        private DbSet<Comment> _commentEntities;
        private DbSet<Follower> _followerEntities;
        private DbSet<Favorite> _favoriteEntities;

        public NotificationRepository(FoodForumDbContext context) : base(context)
        {
            _userNotiEntities = _context.Set<UserNotification>();
            _recipeEntities = _context.Set<Recipe>();
            _discussionEntities = _context.Set<Discussion>();
            _commentEntities = _context.Set<Comment>();
            _followerEntities = _context.Set<Follower>();
            _favoriteEntities = _context.Set<Favorite>();
            _adminNotiEntities = _context.Set<AdminNotification>();
        }

        public async Task<(int, string, List<long>)> CreateNotification(NotificationType type, NotificationTarget target, long actorId, long targetId, bool isAdmin = false) 
        {
            List<long> userIds = new List<long>();
            var resultMessage = (1, "", userIds);
            NotificationEvent? notification = null;
            try
            {
                notification = new NotificationEvent()
                {
                    ActorId = actorId,
                    CreatedAt = DateTime.Now,
                    TargetId = targetId,
                    Type = type,
                    Target = target,
                };
                notification = await Add(notification);
                if (notification == null)
                {
                    throw new Exception("Lỗi kết nối cơ sở dữ liệu!");
                }
                switch(type)
                {
                    case NotificationType.Follow:
                        switch (target)
                        {
                            case NotificationTarget.User:
                                var follower = _followerEntities.FirstOrDefault(f => f.FollowerId == targetId);
                                if (follower == null)
                                {
                                    throw new Exception("Không tìm thấy target ID!");
                                }
                                userIds.Add(follower.UserId);
                                break;
                        }
                        break;
                    case NotificationType.Favorite:
                        switch (target)
                        {
                            case NotificationTarget.Recipe:
                                var recipe = _recipeEntities.FirstOrDefault(r => r.RecipeId == targetId);
                                if (recipe == null)
                                {
                                    var favorite = _favoriteEntities.FirstOrDefault(f => f.FavoriteId == targetId);
                                    if (favorite == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    recipe = _recipeEntities.FirstOrDefault(r => r.RecipeId == favorite.RecipeId);
                                    if (recipe == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                }
                                userIds.Add(recipe.UserId);
                                break;
                        }
                        break;
                }
                if (!isAdmin)
                {
                    switch (type)
                    {
                        case NotificationType.Comment:
                        case NotificationType.Create:
                        case NotificationType.Update:
                            _adminNotiEntities.Add(new AdminNotification()
                            {
                                IsRead = false,
                                NotiEventId = notification.NotiEventId,
                                CreatedAt = DateTime.Now,
                            });
                            break;
                    }
                } else
                {
                    switch (type)
                    {
                        case NotificationType.Comment:
                            switch (target)
                            {
                                case NotificationTarget.Discussion:
                                    var discussion = _discussionEntities.Include("Comments").FirstOrDefault(d => d.DiscussionId == targetId);
                                    if (discussion == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(discussion.UserId);
                                    if (discussion.Comments != null && discussion.Comments.Any())
                                    {
                                        var comments = discussion.Comments.Where(c => c.DiscussionId == discussion.DiscussionId && c.UserId != actorId && c.UserId != discussion.UserId);
                                        if (comments.Any())
                                        {
                                            userIds.AddRange(comments.Select(c => c.UserId));
                                        }
                                    }
                                    break;
                                case NotificationTarget.Recipe:
                                    var recipe = _recipeEntities.Include("Comments").Include("Favorites").FirstOrDefault(r => r.RecipeId == targetId);
                                    if (recipe == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(recipe.UserId);
                                    if (recipe.Comments != null && recipe.Comments.Any())
                                    {
                                        var comments = recipe.Comments.Where(c => c.RecipeId == recipe.RecipeId && c.UserId != actorId && c.UserId != recipe.UserId);
                                        if (comments.Any())
                                        {
                                            userIds.AddRange(comments.Select(c => c.UserId));
                                        }
                                    }
                                    if (recipe.Favorites != null && recipe.Favorites.Any())
                                    {
                                        var favorites = recipe.Favorites.Where(c => c.RecipeId == recipe.RecipeId && c.UserId != actorId && c.UserId != recipe.UserId);
                                        if (favorites.Any())
                                        {
                                            userIds.AddRange(favorites.Select(c => c.UserId));
                                        }
                                    }
                                    break;
                            }
                            break;
                        case NotificationType.Create:
                            break;
                        case NotificationType.Update:
                            switch (target)
                            {
                                case NotificationTarget.Discussion:
                                    var discussion = _discussionEntities.FirstOrDefault(d => d.DiscussionId == targetId);
                                    if (discussion == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(discussion.UserId);
                                    break;
                                case NotificationTarget.Recipe:
                                    var recipe = _recipeEntities.Include("Favorites").FirstOrDefault(r => r.RecipeId == targetId);
                                    if (recipe == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(recipe.UserId);
                                    if (recipe.Favorites != null && recipe.Favorites.Any())
                                    {
                                        var favorites = recipe.Favorites.Where(c => c.RecipeId == recipe.RecipeId && c.UserId != actorId && c.UserId != recipe.UserId);
                                        if (favorites.Any())
                                        {
                                            userIds.AddRange(favorites.Select(c => c.UserId));
                                        }
                                    }
                                    break;
                            }
                            break;
                        case NotificationType.Deny:
                            switch (target)
                            {
                                case NotificationTarget.Recipe:
                                    var recipe = _recipeEntities.FirstOrDefault(r => r.RecipeId == targetId);
                                    if (recipe == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(recipe.UserId);
                                    break;
                                case NotificationTarget.Discussion:
                                    var discussion = _discussionEntities.FirstOrDefault(d => d.DiscussionId == targetId);
                                    if (discussion == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(discussion.UserId);
                                    break;
                                case NotificationTarget.RecipeComment:
                                case NotificationTarget.DiscussionComment:
                                    var comment = _commentEntities.FirstOrDefault(c => c.CommentId == targetId);
                                    if (comment == null)
                                    {
                                        throw new Exception("Không tìm thấy target ID!");
                                    }
                                    userIds.Add(comment.UserId);
                                    break;
                            }
                            break;
                    }
                }
                userIds = userIds.Distinct().Where(id => id != actorId).ToList();
                if (userIds != null && userIds.Count > 0)
                {
                    List<UserNotification> userNotifications = userIds.Select(userId => new UserNotification()
                    {
                        IsRead = false,
                        NotiEventId = notification.NotiEventId,
                        UserId = userId,
                    }).ToList();
                    if (userNotifications != null && userNotifications.Count > 0)
                    {
                        _userNotiEntities.AddRange(userNotifications);
                    }
                    resultMessage.Item3 = userIds;
                }
                _context.SaveChanges();
                resultMessage.Item2 = "Tạo thông báo thành công.";
            } catch(Exception ex)
            {
                resultMessage.Item1 = -1;
                resultMessage.Item2 = ex.ToString();
                resultMessage.Item3 = userIds;
            } finally
            {
                if(resultMessage.Item1 != 1 && notification != null)
                {
                    await Delete(notification);
                }
            }
            return resultMessage;
        }
    }
}
