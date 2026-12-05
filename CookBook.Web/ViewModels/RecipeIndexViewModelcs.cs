using CookBook.Data.Models;


namespace CookBook.Web.ViewModels
{
    public class RecipeIndexViewModelcs
    {
        public class RecipeIndexViewModel
        {
            public IEnumerable<Recipe> Recipes { get; set; }
                = new List<Recipe>();

            public IEnumerable<Category> Categories { get; set; }
                = new List<Category>();

            public string? SearchTerm { get; set; }

            public int? CategoryId { get; set; }

            public int CurrentPage { get; set; } = 1;

            public int PageSize { get; set; } = 6;

            public int TotalPages { get; set; }

            public bool HasPreviousPage => CurrentPage > 1;

            public bool HasNextPage => CurrentPage < TotalPages;
        }
    }
}
