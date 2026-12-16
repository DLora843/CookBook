namespace CookBook.Web.ViewModels
{
    public class AdminRecipeListViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? CategoryName { get; set; }

        public int PreparationTimeMinutes { get; set; }
    }
}
