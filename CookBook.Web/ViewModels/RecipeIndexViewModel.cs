
namespace CookBook.Web.ViewModels
{
    public class RecipeIndexViewModel
    {
        public IEnumerable<RecipeCardViewModel> Recipes { get; set; }
            = new List<RecipeCardViewModel>();

        public IEnumerable<CategoryListViewModel> Categories { get; set; }
            = new List<CategoryListViewModel>();

        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalRecipes { get; set; }

        public int PageSize { get; set; } = 6;

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
