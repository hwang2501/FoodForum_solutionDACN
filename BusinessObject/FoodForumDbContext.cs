using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject
{
    public class FoodForumDbContext : DbContext
    {
        public FoodForumDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<RecipeType> RecipeTypes { get; set; }
        public DbSet<Comment> Comments { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Discussion> Discussions { get; set; }

        public DbSet<DiscussionTopic> DiscussionTopics { get; set; }

        public DbSet<Rating> Ratings { get; set; }

        public DbSet<Follower> Followers { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<TokenLifeTime> TokenLifeTimes { get; set; }

        public DbSet<NotificationEvent> NotificationEvents { get; set; }

        public DbSet<UserNotification> UserNotifications { get; set; }

        public DbSet<AdminNotification> AdminNotifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(new User()
            {
                AvatarUrl = "jm_denis.jpg",
                Bio = "I'm a food lover",
                CreatedAt = DateTime.Now,
                Email = "admin@gmail.com",
                Fullname = "Admin",
                PasswordHash = "TVRJelZFbFRTMFZaUms5UFJFWlBVbFZOWDFOVlVFVlNYMU5GUTFKRlZGOUxSVms9",
                Role = Models.Enum.Role.Admin,
                UserId = 1,
                Username = "admin",
                IsActive = true,
            });
        }
    }
}
