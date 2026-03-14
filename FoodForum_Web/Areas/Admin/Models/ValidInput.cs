namespace FoodForum_Web.Areas.Admin.Models
{
    public interface ValidInput
    {
        (bool, string) IsCreateModelValid();
        (bool, string) IsUpdateModelValid();

        (bool, string) IsValid();
    }
}
