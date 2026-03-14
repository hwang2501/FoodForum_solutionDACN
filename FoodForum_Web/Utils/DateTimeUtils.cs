using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Globalization;

namespace FoodForum_Web.Utils
{
    public class DateTimeUtils
    {
        public static string GetDateVNString(DateTime time)
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            string formattedDate = time.ToString("dd MMMM yyyy", culture);
            return formattedDate;
        }
        public static string GetDateTimeVNString(DateTime time)
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            string formattedDate = time.ToString("dd MMMM yyyy HH:mm", culture);
            return formattedDate;
        }
    }
}
