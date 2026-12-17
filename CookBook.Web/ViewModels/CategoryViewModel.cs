
using System.ComponentModel.DataAnnotations;

namespace CookBook.Web.ViewModels
{
    public class CategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Моля, въведете име на категория.")]
        [StringLength(50, ErrorMessage = "Името не може да бъде по-дълго от 50 символа.")]
        public string Name { get; set; } = null!;

        [StringLength(200, ErrorMessage = "Описанието не може да бъде по-дълго от 200 символа.")]
        public string? Description { get; set; }
    }
}
