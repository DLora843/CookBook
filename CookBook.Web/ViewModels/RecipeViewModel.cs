using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CookBook.Web.ViewModels
{
    public class RecipeViewModel
    {
        [Required(ErrorMessage = "Моля, въведете име на рецептата.")]
        [StringLength(100, ErrorMessage = "Името не може да бъде по-дълго от 100 символа.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Моля, въведете описание.")]
        [StringLength(1000, ErrorMessage = "Описанието не може да бъде по-дълго от 1000 символа.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Моля, въведете инструкции за приготвяне.")]
        public string Instructions { get; set; } = null!;

        [Range(1, 600, ErrorMessage = "Времето трябва да е между 1 и 600 минути.")]
        public int PreparationTimeMinutes { get; set; }

        [Range(1, 50, ErrorMessage = "Порциите трябва да са между 1 и 50.")]
        public int Servings { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Моля, изберете категория.")]
        public int CategoryId { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();

        public List<RecipeIngredientInputViewModel> Ingredients { get; set; }
            = new List<RecipeIngredientInputViewModel>();

        public IEnumerable<SelectListItem> AvailableIngredients { get; set; }
            = new List<SelectListItem>();
    }
}