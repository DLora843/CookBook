
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class IngredientsController : Controller
    {
        private readonly IIngredientService _ingredientService;

        public IngredientsController(IIngredientService ingredientService)
        {
            _ingredientService = ingredientService;
        }

        // Списък с продуктите
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var ingredients = await _ingredientService.GetAllAsync();

            var model = ingredients.Select(ingredient => new IngredientAdminViewModel
            {
                Id = ingredient.Id,
                Name = ingredient.Name,
                Unit = ingredient.Unit
            }).ToList();

            return View(model);
        }

        // Форма за добавяне
        [HttpGet]
        public IActionResult Create()
        {
            return View(new IngredientViewModel());
        }

        // Добавяне на продукт
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IngredientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ingredient = new Ingredient
            {
                Name = model.Name,
                Unit = model.Unit
            };

            var result = await _ingredientService.AddAsync(ingredient);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Продуктът не беше добавен. Възможно е вече да съществува.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Продуктът е добавен успешно!";

            return RedirectToAction(nameof(Index));
        }

        // Форма за редактиране
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ingredient = await _ingredientService.GetByIdAsync(id);

            if (ingredient == null)
            {
                return NotFound();
            }

            var model = new IngredientViewModel
            {
                Id = ingredient.Id,
                Name = ingredient.Name,
                Unit = ingredient.Unit
            };

            return View(model);
        }

        // Запазване на редакциите
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            IngredientViewModel model)
        {
            model.Id = id;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ingredient = await _ingredientService.GetByIdAsync(id);

            if (ingredient == null)
            {
                return NotFound();
            }

            ingredient.Name = model.Name;
            ingredient.Unit = model.Unit;

            var result = await _ingredientService.UpdateAsync(ingredient);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха запазени. Възможно е вече да съществува продукт с това име.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Продуктът е редактиран успешно!";

            return RedirectToAction(nameof(Index));
        }

        // Изтриване на продукт
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ingredientService.DeleteAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Продуктът е изтрит успешно!";
            }
            else
            {
                TempData["ErrorMessage"] = "Продуктът не беше изтрит.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
