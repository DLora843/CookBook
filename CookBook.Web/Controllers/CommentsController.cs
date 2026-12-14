
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using CookBook.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CookBook.Web.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly UserManager<IdentityUser> _userManager;

        public CommentsController(
            ICommentService commentService,
            UserManager<IdentityUser> userManager)
        {
            _commentService = commentService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int recipeId)
        {
            var comments = await _commentService.GetAllAsync(recipeId);

            var userIds = comments
                .Select(c => c.UserId)
                .Distinct()
                .ToList();

            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);

            var model = comments.Select(c => new CommentViewModel
            {
                Id = c.Id,
                Content = c.Content,
                RecipeId = c.RecipeId,
                UserName = users.GetValueOrDefault(c.UserId) ?? "Потребител",
                CreatedOn = c.CreatedOn
            });

            return View(model);
        }

        [HttpGet]
        public IActionResult Create(int recipeId)
        {
            return View(new CommentViewModel
            {
                RecipeId = recipeId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CommentViewModel model)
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

            var comment = new Comment
            {
                Content = model.Content,
                RecipeId = model.RecipeId,
                UserId = userId
            };

            var result = await _commentService.AddAsync(comment);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Коментарът не беше записан. Провери дали рецептата съществува и опитай отново.");

                return View(model);
            }

            return RedirectToAction(
                "Details",
                "Recipes",
                new { id = model.RecipeId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int recipeId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var isAdministrator = User.IsInRole("Administrator");

            var result = await _commentService.DeleteAsync(
                id,
                userId,
                isAdministrator);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Коментарът не беше изтрит или нямаш права за това.";
            }
            else
            {
                TempData["SuccessMessage"] =
                    "Коментарът беше изтрит успешно.";
            }

            return RedirectToAction(
                "Details",
                "Recipes",
                new { id = recipeId });
        }
    }
}
