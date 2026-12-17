using System.ComponentModel.DataAnnotations;

namespace CookBook.Web.ViewModels
{
    public class RecipeIngredientInputViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Моля, изберете продукт.")]
        public int IngredientId { get; set; }

        [Required(ErrorMessage = "Моля, въведете количество.")]
        [Range(0.01, 100000,
            ErrorMessage = "Количеството трябва да е между 0.01 и 100000.")]
        public decimal Quantity { get; set; }
    }
}