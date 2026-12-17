
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Services.Implementations
{
    public class RecipeService : IRecipeService
    {
        private readonly ApplicationDbContext _context;

        public RecipeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync()
        {
            return await _context.Recipes
                .Where(r => !r.IsDeleted)
                .Include(r => r.Category)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            return await _context.Recipes
                .Where(r => !r.IsDeleted && r.Id == id)
                .Include(r => r.Category)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Recipe>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllAsync();
            }

            searchTerm = searchTerm.Trim();

            return await _context.Recipes
                .Where(r => !r.IsDeleted &&
                            r.Title.Contains(searchTerm))
                .Include(r => r.Category)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recipe>> FilterAsync(
            string? searchTerm,
            int? categoryId)
        {
            var query = _context.Recipes
                .Where(r => !r.IsDeleted)
                .Include(r => r.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(r =>
                    r.Title.Contains(searchTerm));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(r =>
                    r.CategoryId == categoryId.Value);
            }

            return await query
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task<int> GetFilteredCountAsync(
            string? searchTerm,
            int? categoryId)
        {
            var query = _context.Recipes
                .Where(r => !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(r =>
                    r.Title.Contains(searchTerm));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(r =>
                    r.CategoryId == categoryId.Value);
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Recipe>> GetFilteredPageAsync(
            string? searchTerm,
            int? categoryId,
            int page,
            int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);

            var query = _context.Recipes
                .Where(r => !r.IsDeleted)
                .Include(r => r.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(r =>
                    r.Title.Contains(searchTerm));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(r =>
                    r.CategoryId == categoryId.Value);
            }

            return await query
                .OrderByDescending(r => r.CreatedOn)
                .ThenByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ingredient>> GetAvailableIngredientsAsync()
        {
            return await _context.Ingredients
                .Where(i => !i.IsDeleted)
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        public async Task<List<Ingredient>?> GetValidIngredientsAsync(
            IEnumerable<int> ingredientIds)
        {
            var ids = ingredientIds.ToList();

            if (ids.Count == 0 ||
                ids.Any(id => id <= 0) ||
                ids.Distinct().Count() != ids.Count)
            {
                return null;
            }

            var ingredients = await _context.Ingredients
                .Where(i => !i.IsDeleted && ids.Contains(i.Id))
                .ToListAsync();

            return ingredients.Count == ids.Count
                ? ingredients
                : null;
        }

        public async Task<bool> UpdateRecipeIngredientsAsync(
            Recipe recipe,
            IEnumerable<RecipeIngredient> recipeIngredients)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == recipe.CategoryId && !c.IsDeleted);

            if (!categoryExists)
            {
                return false;
            }

            var newIngredients = recipeIngredients.ToList();

            var existingIngredients = await _context.RecipeIngredients
                .Where(ri => ri.RecipeId == recipe.Id)
                .ToListAsync();

            var newIngredientIds = newIngredients
                .Select(ri => ri.IngredientId)
                .ToHashSet();

            var ingredientsToRemove = existingIngredients
                .Where(ri => !newIngredientIds.Contains(ri.IngredientId))
                .ToList();

            _context.RecipeIngredients.RemoveRange(ingredientsToRemove);

            foreach (var newIngredient in newIngredients)
            {
                var existingIngredient = existingIngredients
                    .FirstOrDefault(ri => ri.IngredientId == newIngredient.IngredientId);

                if (existingIngredient != null)
                {
                    existingIngredient.Quantity = newIngredient.Quantity;
                    existingIngredient.Unit = newIngredient.Unit;
                }
                else
                {
                    await _context.RecipeIngredients.AddAsync(
                        new RecipeIngredient
                        {
                            RecipeId = recipe.Id,
                            IngredientId = newIngredient.IngredientId,
                            Quantity = newIngredient.Quantity,
                            Unit = newIngredient.Unit
                        });
                }
            }

            if (_context.Entry(recipe).State == EntityState.Detached)
            {
                _context.Recipes.Update(recipe);
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddAsync(Recipe recipe)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == recipe.CategoryId && !c.IsDeleted);

            if (!categoryExists)
            {
                return false;
            }

            await _context.Recipes.AddAsync(recipe);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Recipe recipe)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == recipe.CategoryId && !c.IsDeleted);

            if (!categoryExists)
            {
                return false;
            }

            var entry = _context.Entry(recipe);

            if (entry.State == EntityState.Detached)
            {
                _context.Recipes.Update(recipe);
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

            if (recipe == null)
            {
                return false;
            }

            recipe.IsDeleted = true;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
