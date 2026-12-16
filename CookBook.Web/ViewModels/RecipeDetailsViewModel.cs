namespace CookBook.Web.ViewModels
{
    public class RecipeDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Instructions { get; set; } = null!;

        public int PreparationTimeMinutes { get; set; }

        public int Servings { get; set; }

        public string? ImageUrl { get; set; }

        public string CategoryName { get; set; } = null!;

        public List<RecipeIngredientViewModel> Ingredients { get; set; }
            = new();

        public List<CommentViewModel> Comments { get; set; }
            = new();

        public List<RatingViewModel> Ratings { get; set; }
            = new();

        public double AverageRating { get; set; }

        public int RatingCount { get; set; }

        public bool CanManageRecipe { get; set; }
    }
}