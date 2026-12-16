namespace CookBook.Web.ViewModels
{
    public class RecipeCardViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;


        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

    }
}
