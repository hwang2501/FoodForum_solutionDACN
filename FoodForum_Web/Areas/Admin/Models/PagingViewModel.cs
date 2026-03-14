namespace FoodForum_Web.Areas.Admin.Models
{
    public class PagingViewModel<TEntity> where TEntity : class
    {
        public IEnumerable<TEntity> List { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; }

        public int TotalPages { get; set; } = 1;

        public int TotalAmount { get; set; } = 0;

        public int CurrentPosition { get; set; } = 1;

        public string? Search { get; set; }
    }
}
