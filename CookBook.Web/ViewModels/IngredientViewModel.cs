using System.ComponentModel.DataAnnotations;

namespace CookBook.Web.ViewModels
{
    public class IngredientViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на продукта е задължително.")]
        [StringLength(100, ErrorMessage = "Името не може да бъде над 100 символа.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Мерната единица не може да бъде над 50 символа.")]
        public string? Unit { get; set; }
    }
}