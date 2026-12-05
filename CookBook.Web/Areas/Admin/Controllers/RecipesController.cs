using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        // Списък с всички рецепти
        public async Task<IActionResult> Index()
        {
            var recipes = await _recipeService.GetAllAsync();
            return View(recipes);
        }

        // Форма за добавяне
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View();
        }

        // Добавяне на рецепта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe)
        {
            ModelState.Remove(nameof(recipe.Category));

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAsync();
                return View(recipe);
            }

            recipe.CreatedOn = DateTime.UtcNow;

            var result = await _recipeService.AddAsync(recipe);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Рецептата не беше записана.");

                ViewBag.Categories = await _categoryService.GetAllAsync();
                return View(recipe);
            }

            TempData["SuccessMessage"] = "Рецептата е добавена успешно!";

            return RedirectToAction(nameof(Index));
        }

        // Форма за редактиране
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);

            if (recipe == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _categoryService.GetAllAsync();

            return View(recipe);
        }

        // Запазване на редактираната рецепта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recipe recipe)
        {
            if (id != recipe.Id)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(recipe.Category));

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAsync();
                return View(recipe);
            }

            var existingRecipe = await _recipeService.GetByIdAsync(id);

            if (existingRecipe == null)
            {
                return NotFound();
            }

            existingRecipe.Title = recipe.Title;
            existingRecipe.Description = recipe.Description;
            existingRecipe.Instructions = recipe.Instructions;
            existingRecipe.PreparationTimeMinutes = recipe.PreparationTimeMinutes;
            existingRecipe.Servings = recipe.Servings;
            existingRecipe.ImageUrl = recipe.ImageUrl;
            existingRecipe.CategoryId = recipe.CategoryId;

            var result = await _recipeService.UpdateAsync(existingRecipe);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха запазени.");

                ViewBag.Categories = await _categoryService.GetAllAsync();
                return View(recipe);
            }

            TempData["SuccessMessage"] = "Рецептата е редактирана успешно!";

            return RedirectToAction(nameof(Index));
        }

        // Изтриване на рецепта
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

            TempData["SuccessMessage"] = result
                ? "Рецептата е изтрита успешно!"
                : "Рецептата не беше изтрита.";

            return RedirectToAction(nameof(Index));
        }
    }
}