using BusinessObject.Models;
using BusinessObject.Models.Enum;
using FoodForum_Web.Models.Notifications;
using iText.Layout.Element;
using System.Text;
using System.Text.Json;

namespace FoodForum_Web.Utils
{
    public class ViewUtils
    {
        public static User GetSessionUser(HttpContext context)
        {
            var userJson = context.Session.GetString("USER");
            if (string.IsNullOrEmpty(userJson))
            {
                return null;
            }
            return JsonSerializer.Deserialize<User>(userJson);
        }

        public static string GetTimeCompareTillNow(DateTime datetime)
        {
            DateTime now = DateTime.Now;
            TimeSpan nTime = now - datetime;
            int minutes = (int)nTime.TotalMinutes;
            int hours = (int)nTime.TotalHours;
            int days = (int)nTime.TotalDays;
            int months = (int)(nTime.TotalDays / 30);
            int years = (int)(nTime.TotalDays / 365);
            if (minutes < 1)
            {
                return "Vừa xong";
            }
            else if (minutes < 60)
            {
                return $"{minutes} phút trước";
            }
            else if (hours < 24)
            {
                return $"{hours} giờ trước";
            }
            else if (days < 30)
            {
                return $"{days} ngày trước";
            }
            else if (months < 12)
            {
                return $"{months} tháng trước";
            }
            else
            {
                return $"{years} năm trước";
            }
        }
    }
}
