
using CookBook.Data.Models;

namespace CookBook.Web.ViewModels
{
    public class RecipeIndexViewModel
    {
        public IEnumerable<Recipe> Recipes { get; set; }
            = new List<Recipe>();

        public IEnumerable<Category> Categories { get; set; }
            = new List<Category>();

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
