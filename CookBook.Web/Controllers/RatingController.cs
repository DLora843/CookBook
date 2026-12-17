using System.Security.Claims;
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Web.Controllers
{
    public class RatingController : Controller
    {
        private readonly IRatingService _ratingService;
        private readonly UserManager<IdentityUser> _userManager;

        public RatingController(
            IRatingService ratingService,
            UserManager<IdentityUser> userManager)
        {
            _ratingService = ratingService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int recipeId)
        {
            var ratings = await _ratingService.GetAllAsync(recipeId);

            var userIds = ratings
                .Select(r => r.UserId)
                .Distinct()
                .ToList();

            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);

            var model = ratings.Select(r => new RatingViewModel
            {
                Id = r.Id,
                Value = r.Value,
                RecipeId = recipeId,
                UserName = users.GetValueOrDefault(r.UserId) ?? "Потребител",
                CreatedOn = r.CreatedOn
            });

            return View(model);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Create(int recipeId)
        {
            return View(new RatingViewModel
            {
                RecipeId = recipeId
            });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RatingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var result = await _ratingService.AddOrUpdateAsync(
                model.RecipeId,
                userId,
                model.Value);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Оценката беше записана успешно.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Оценката не беше записана. Провери дали рецептата съществува и дали стойността е между 1 и 5.";
            }

            return RedirectToAction(
                "Details", 
                "Recipes",
                new { id = model.RecipeId });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int recipeId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var result = await _ratingService.DeleteAsync(
                recipeId, 
                userId);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Оценката беше изтрита успешно.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Не беше намерена твоя оценка за тази рецепта.";
            }

            return RedirectToAction(
                "Details", 
                "Recipes",
                new { id = recipeId });
        }
    }
}
