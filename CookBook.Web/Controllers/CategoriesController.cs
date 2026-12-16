
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.Web.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();

            var model = categories.Select(category => new CategoryListViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryDetailsViewModel
            {
                Name = category.Name,
                Description = category.Description,
                Recipes = category.Recipes?
                    .Where(recipe => !recipe.IsDeleted)
                    .Select(recipe => new CategoryRecipeViewModel
                    {
                        Id = recipe.Id,
                        Title = recipe.Title,
                        Description = recipe.Description,
                        ImageUrl = recipe.ImageUrl
                    })
                    .ToList() ?? new List<CategoryRecipeViewModel>()
            };

            return View(model);
        }
    }
}
