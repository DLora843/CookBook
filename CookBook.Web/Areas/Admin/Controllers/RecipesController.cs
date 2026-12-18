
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

        private async Task LoadFormDataAsync(RecipeViewModel model)
        {
            var categories = await _categoryService.GetAllAsync();

            model.Categories = categories.Select(category =>
                new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = category.Name,
                    Selected = category.Id == model.CategoryId
                }).ToList();

            var ingredients = await _recipeService
                .GetAvailableIngredientsAsync();

            model.AvailableIngredients = ingredients.Select(ingredient =>
                new SelectListItem
                {
                    Value = ingredient.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(ingredient.Unit)
                        ? ingredient.Name
                        : $"{ingredient.Name} ({ingredient.Unit})"
                }).ToList();
        }

        private async Task<List<Ingredient>?> ValidateIngredientsAsync(
            RecipeViewModel model)
        {
            if (model.Ingredients == null ||
                model.Ingredients.Count == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Добавете поне един продукт към рецептата.");

                return null;
            }

            var ingredientIds = model.Ingredients
                .Select(i => i.IngredientId)
                .ToList();

            if (ingredientIds.Any(id => id <= 0))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Моля, изберете продукт за всеки ред.");

                return null;
            }

            if (ingredientIds.Distinct().Count() != ingredientIds.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Един и същ продукт не може да бъде добавен два пъти.");

                return null;
            }

            if (model.Ingredients.Any(i => i.Quantity <= 0))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Количеството на всеки продукт трябва да е по-голямо от нула.");

                return null;
            }

            var ingredients = await _recipeService
                .GetValidIngredientsAsync(ingredientIds);

            if (ingredients == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Избран е невалиден или неактивен продукт.");

                return null;
            }

            return ingredients;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new RecipeViewModel
            {
                Ingredients = new List<RecipeIngredientInputViewModel>
                {
                    new RecipeIngredientInputViewModel()
                }
            };

            await LoadFormDataAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipeViewModel model)
        {
            var ingredients = await ValidateIngredientsAsync(model);

            if (!ModelState.IsValid || ingredients == null)
            {
                await LoadFormDataAsync(model);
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
                IsDeleted = false,

                RecipeIngredients = model.Ingredients.Select(input =>
                {
                    var ingredient = ingredients.First(
                        i => i.Id == input.IngredientId);

                    return new RecipeIngredient
                    {
                        IngredientId = ingredient.Id,
                        Quantity = input.Quantity,
                        Unit = string.IsNullOrWhiteSpace(ingredient.Unit)
                            ? "бр."
                            : ingredient.Unit
                    };
                }).ToList()
            };

            var result = await _recipeService.AddAsync(recipe);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Рецептата не беше добавена.");

                await LoadFormDataAsync(model);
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
                CategoryId = recipe.CategoryId,

                Ingredients = recipe.RecipeIngredients?
                    .Where(ri => ri.Ingredient != null &&
                                 !ri.Ingredient.IsDeleted)
                    .Select(ri => new RecipeIngredientInputViewModel
                    {
                        IngredientId = ri.IngredientId,
                        Quantity = ri.Quantity
                    })
                    .ToList() ?? new List<RecipeIngredientInputViewModel>()
            };

            if (model.Ingredients.Count == 0)
            {
                model.Ingredients.Add(
                    new RecipeIngredientInputViewModel());
            }

            await LoadFormDataAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            RecipeViewModel model)
        {
            var existingRecipe = await _recipeService.GetByIdAsync(id);

            if (existingRecipe == null)
            {
                return NotFound();
            }

            var ingredients = await ValidateIngredientsAsync(model);

            if (!ModelState.IsValid || ingredients == null)
            {
                await LoadFormDataAsync(model);
                return View(model);
            }

            existingRecipe.Title = model.Title;
            existingRecipe.Description = model.Description;
            existingRecipe.Instructions = model.Instructions;
            existingRecipe.PreparationTimeMinutes =
                model.PreparationTimeMinutes;
            existingRecipe.Servings = model.Servings;
            existingRecipe.ImageUrl = model.ImageUrl;
            existingRecipe.CategoryId = model.CategoryId;

            var newRecipeIngredients = model.Ingredients.Select(input =>
            {
                var ingredient = ingredients.First(
                    i => i.Id == input.IngredientId);

                return new RecipeIngredient
                {
                    RecipeId = existingRecipe.Id,
                    IngredientId = ingredient.Id,
                    Quantity = input.Quantity,
                    Unit = string.IsNullOrWhiteSpace(ingredient.Unit)
                        ? "бр."
                        : ingredient.Unit
                };
            }).ToList();

            var result = await _recipeService.UpdateRecipeIngredientsAsync(
                existingRecipe,
                newRecipeIngredients);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха запазени.");

                await LoadFormDataAsync(model);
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
