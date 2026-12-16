
namespace CookBook.Web.ViewModels
{
    public class CategoryDetailsViewModel
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public IEnumerable<CategoryRecipeViewModel> Recipes { get; set; }
            = new List<CategoryRecipeViewModel>();
    }

    public class CategoryRecipeViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }
    }
}
