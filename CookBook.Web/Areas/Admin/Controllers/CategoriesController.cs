
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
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

            var model = categories.Select(category => new CategoryAdminViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            }).ToList();

            return View(model);
        }

        // Форма за добавяне
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryViewModel());
        }

        // Добавяне на категория
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = new Category
            {
                Name = model.Name,
                Description = model.Description,
                IsDeleted = false
            };

            var result = await _categoryService.AddAsync(category);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Категорията не беше добавена.");

                return View(model);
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

            var model = new CategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return View(model);
        }

        // Запазване на редакциите
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CategoryViewModel model)
        {
            model.Id = id;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingCategory = await _categoryService.GetByIdAsync(id);

            if (existingCategory == null)
            {
                return NotFound();
            }

            existingCategory.Name = model.Name;
            existingCategory.Description = model.Description;

            var result = await _categoryService.UpdateAsync(existingCategory);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Промените не бяха запазени.");

                return View(model);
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

            if (result)
            {
                TempData["SuccessMessage"] = "Категорията е изтрита успешно!";
            }
            else
            {
                TempData["ErrorMessage"] = "Категорията не беше изтрита.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
