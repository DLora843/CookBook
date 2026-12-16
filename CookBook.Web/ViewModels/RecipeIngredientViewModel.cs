namespace CookBook.Web.ViewModels
{
    public class RecipeIngredientViewModel
    {
        public string IngredientName { get; set; } = null!;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = null!;
    }
}
