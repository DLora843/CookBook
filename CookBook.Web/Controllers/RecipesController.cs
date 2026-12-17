
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CookBook.Web.Controllers
{
    public class RecipesController : Controller
    {
        private readonly IRecipeService _recipeService;
        private readonly ICommentService _commentService;
        private readonly IRatingService _ratingService;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public RecipesController(
            IRecipeService recipeService,
            ICommentService commentService,
            IRatingService ratingService,
            ICategoryService categoryService,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _recipeService = recipeService;
            _commentService = commentService;
            _ratingService = ratingService;
            _categoryService = categoryService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? searchTerm,
            int? categoryId,
            int page = 1)
        {
            const int pageSize = 6;

            var totalRecipes = await _recipeService.GetFilteredCountAsync(
                searchTerm, categoryId);

            var totalPages = (int)Math.Ceiling(
                totalRecipes / (double)pageSize);

            page = totalPages > 0
                ? Math.Clamp(page, 1, totalPages)
                : 1;

            var recipes = await _recipeService.GetFilteredPageAsync(
                searchTerm,
                categoryId,
                page,
                pageSize);

            var categories = await _categoryService.GetAllAsync();

            var viewModel = new RecipeIndexViewModel
            {
                Recipes = recipes.Select(recipe => new RecipeCardViewModel
                {
                    Id = recipe.Id,
                    Title = recipe.Title,
                    Description = recipe.Description,
                    ImageUrl = recipe.ImageUrl
                }).ToList(),

                Categories = categories.Select(category =>
                    new CategoryListViewModel
                    {
                        Id = category.Id,
                        Name = category.Name,
                        Description = category.Description
                    }).ToList(),

                SearchTerm = searchTerm,
                CategoryId = categoryId,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalRecipes = totalRecipes,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);

            if (recipe == null)
            {
                return NotFound();
            }

            var comments = await _commentService.GetAllAsync(id);

            var userIds = comments
                .Select(c => c.UserId)
                .Distinct()
                .ToList();

            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);

            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var isAdministrator = User.IsInRole("Administrator");

            var viewModel = new RecipeDetailsViewModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                Instructions = recipe.Instructions,
                PreparationTimeMinutes = recipe.PreparationTimeMinutes,
                Servings = recipe.Servings,
                ImageUrl = recipe.ImageUrl,
                CategoryName = recipe.Category?.Name ?? "Няма категория",

                CanManageRecipe =
                    isAdministrator ||
                    (!string.IsNullOrWhiteSpace(currentUserId) &&
                     recipe.UserId == currentUserId),

                Ingredients = recipe.RecipeIngredients?
                    .Where(ri => ri.Ingredient != null &&
                                 !ri.Ingredient.IsDeleted)
                    .Select(ri => new RecipeIngredientViewModel
                    {
                        IngredientName = ri.Ingredient.Name,
                        Quantity = ri.Quantity,
                        Unit = ri.Unit
                    })
                    .ToList() ?? new List<RecipeIngredientViewModel>(),

                Comments = comments.Select(c => new CommentViewModel
                {
                    Id = c.Id,
                    Content = c.Content,
                    RecipeId = c.RecipeId,
                    UserName = users.GetValueOrDefault(c.UserId) ?? "Потребител",
                    CreatedOn = c.CreatedOn,
                    CanDelete = isAdministrator || c.UserId == currentUserId
                }).ToList(),

                Ratings = (await _ratingService.GetAllAsync(id))
                    .Select(r => new RatingViewModel
                    {
                        Id = r.Id,
                        Value = r.Value,
                        RecipeId = r.RecipeId,
                        CreatedOn = r.CreatedOn
                    })
                    .ToList(),

                AverageRating = await _ratingService.GetAverageAsync(id),
                RatingCount = await _ratingService.GetCountAsync(id)
            };

            return View(viewModel);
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

            var ingredients = await _context.Ingredients
                .Where(i => !i.IsDeleted)
                .OrderBy(i => i.Name)
                .ToListAsync();

            model.AvailableIngredients = ingredients.Select(ingredient =>
                new SelectListItem
                {
                    Value = ingredient.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(ingredient.Unit)
                        ? ingredient.Name
                        : $"{ingredient.Name} ({ingredient.Unit})"
                }).ToList();
        }

        private async Task<List<Ingredient>> ValidateIngredientsAsync(
            RecipeViewModel model)
        {
            if (model.Ingredients == null ||
                model.Ingredients.Count == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Добавете поне един продукт към рецептата.");

                return new List<Ingredient>();
            }

            var ingredientIds = model.Ingredients
                .Select(i => i.IngredientId)
                .ToList();

            if (ingredientIds.Any(id => id <= 0))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Моля, изберете продукт за всеки ред.");

                return new List<Ingredient>();
            }

            if (ingredientIds.Distinct().Count() != ingredientIds.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Един и същ продукт не може да бъде добавен два пъти.");

                return new List<Ingredient>();
            }

            if (model.Ingredients.Any(i => i.Quantity <= 0))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Количеството на всеки продукт трябва да е по-голямо от нула.");

                return new List<Ingredient>();
            }

            var ingredients = await _context.Ingredients
                .Where(i => !i.IsDeleted &&
                            ingredientIds.Contains(i.Id))
                .ToListAsync();

            if (ingredients.Count != ingredientIds.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Избран е невалиден или неактивен продукт.");

                return new List<Ingredient>();
            }

            return ingredients;
        }

        private bool CanManageRecipe(Recipe recipe)
        {
            if (User.IsInRole("Administrator"))
            {
                return true;
            }

            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return !string.IsNullOrWhiteSpace(currentUserId) &&
                   recipe.UserId == currentUserId;
        }

        [Authorize]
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

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipeViewModel model)
        {
            var ingredients = await ValidateIngredientsAsync(model);

            if (!ModelState.IsValid)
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
                    "Рецептата не беше записана. Опитай отново.");

                await LoadFormDataAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (!CanManageRecipe(recipe))
            {
                return Forbid();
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

        [Authorize]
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

            if (!CanManageRecipe(existingRecipe))
            {
                return Forbid();
            }

            var ingredients = await ValidateIngredientsAsync(model);

            if (!ModelState.IsValid)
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

            _context.RecipeIngredients.RemoveRange(
                existingRecipe.RecipeIngredients);

            existingRecipe.RecipeIngredients.Clear();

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

            _context.RecipeIngredients.AddRange(newRecipeIngredients);

            var result = await _recipeService.UpdateAsync(existingRecipe);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха записани. Опитай отново.");

                await LoadFormDataAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var recipe = await _recipeService.GetByIdAsync(id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (!CanManageRecipe(recipe))
            {
                return Forbid();
            }

            var result = await _recipeService.DeleteAsync(id);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Рецептата не беше изтрита. Опитай отново.";
            }
            else
            {
                TempData["SuccessMessage"] =
                    "Рецептата беше изтрита успешно.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

