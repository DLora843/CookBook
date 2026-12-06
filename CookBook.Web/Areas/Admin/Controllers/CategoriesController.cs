
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Списък с категориите
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }

        // Форма за добавяне
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Добавяне на категория
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            ModelState.Remove(nameof(category.Recipes));

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var result = await _categoryService.AddAsync(category);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Категорията не беше добавена.");

                return View(category);
            }

            TempData["SuccessMessage"] = "Категорията е добавена успешно!";

            return RedirectToAction(nameof(Index));
        }

        // Форма за редактиране
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // Запазване на редакциите
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(category.Recipes));

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var existingCategory = await _categoryService.GetByIdAsync(id);

            if (existingCategory == null)
            {
                return NotFound();
            }

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            var result = await _categoryService.UpdateAsync(existingCategory);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха запазени.");

                return View(category);
            }

            TempData["SuccessMessage"] = "Категорията е редактирана успешно!";

            return RedirectToAction(nameof(Index));
        }

        // Изтриване на категория
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var result = await _categoryService.DeleteAsync(id);

            TempData["SuccessMessage"] = result
                ? "Категорията е изтрита успешно!"
                : "Категорията не беше изтрита.";

            return RedirectToAction(nameof(Index));
        }
    }
}
