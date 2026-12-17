
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CookBook.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class RecipesController : Controller
    {
        private readonly IRecipeService _recipeService;
        private readonly ICategoryService _categoryService;

        public RecipesController(
            IRecipeService recipeService,
            ICategoryService categoryService)
        {
            _recipeService = recipeService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var recipes = await _recipeService.GetAllAsync();

            var model = recipes.Select(recipe => new AdminRecipeListViewModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                CategoryName = recipe.Category?.Name,
                PreparationTimeMinutes = recipe.PreparationTimeMinutes
            }).ToList();

            return View(model);
        }

        private async Task LoadCategoriesAsync(RecipeViewModel model)
        {
            var categories = await _categoryService.GetAllAsync();

            model.Categories = categories.Select(category =>
                new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = category.Name,
                    Selected = category.Id == model.CategoryId
                }).ToList();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new RecipeViewModel();

            await LoadCategoriesAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model);
                return View(model);
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Forbid();
            }

            var recipe = new Recipe
            {
                Title = model.Title,
                Description = model.Description,
                Instructions = model.Instructions,
                PreparationTimeMinutes = model.PreparationTimeMinutes,
                Servings = model.Servings,
                ImageUrl = model.ImageUrl,
                CategoryId = model.CategoryId,
                UserId = userId,
                CreatedOn = DateTime.UtcNow,
                IsDeleted = false
            };

            var result = await _recipeService.AddAsync(recipe);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Рецептата не беше добавена.");

                await LoadCategoriesAsync(model);
                return View(model);
            }

            TempData["SuccessMessage"] =
                "Рецептата е добавена успешно!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);

            if (recipe == null)
            {
                return NotFound();
            }

            var model = new RecipeViewModel
            {
                Title = recipe.Title,
                Description = recipe.Description,
                Instructions = recipe.Instructions,
                PreparationTimeMinutes = recipe.PreparationTimeMinutes,
                Servings = recipe.Servings,
                ImageUrl = recipe.ImageUrl,
                CategoryId = recipe.CategoryId
            };

            await LoadCategoriesAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            RecipeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model);
                return View(model);
            }

            var existingRecipe = await _recipeService.GetByIdAsync(id);

            if (existingRecipe == null)
            {
                return NotFound();
            }

            existingRecipe.Title = model.Title;
            existingRecipe.Description = model.Description;
            existingRecipe.Instructions = model.Instructions;
            existingRecipe.PreparationTimeMinutes =
                model.PreparationTimeMinutes;
            existingRecipe.Servings = model.Servings;
            existingRecipe.ImageUrl = model.ImageUrl;
            existingRecipe.CategoryId = model.CategoryId;

            var result = await _recipeService.UpdateAsync(existingRecipe);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха запазени.");

                await LoadCategoriesAsync(model);
                return View(model);
            }

            TempData["SuccessMessage"] =
                "Рецептата е редактирана успешно!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);

            if (recipe == null)
            {
                return NotFound();
            }

            var result = await _recipeService.DeleteAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Рецептата е изтрита успешно!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Рецептата не беше изтрита.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
