using System.Globalization;
using System.Text;

namespace FoodForum_Web.Utils
{
    public class VietnameseHelper
    {
        public static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Chuẩn hoá về dạng NFD (chữ + dấu tách riêng)
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC)
                     .Replace('đ', 'd')
                     .Replace('Đ', 'D');
        }

        // Hàm Contains bỏ qua dấu tiếng Việt (case-insensitive)
        public static bool ContainsIgnoreVietnamese(string source, string toCheck)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(toCheck))
                return false;

            var src = RemoveDiacritics(source).ToLowerInvariant();
            var tgt = RemoveDiacritics(toCheck).ToLowerInvariant();

            return src.Contains(tgt);
        }
    }
}
