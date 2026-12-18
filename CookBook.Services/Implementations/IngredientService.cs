
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Services.Implementations
{
    public class IngredientService : IIngredientService
    {
        private readonly ApplicationDbContext _context;

        public IngredientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ingredient>> GetAllAsync()
        {
            return await _context.Ingredients
                .Where(i => !i.IsDeleted)
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        public async Task<Ingredient?> GetByIdAsync(int id)
        {
            return await _context.Ingredients
                .FirstOrDefaultAsync(i =>
                    i.Id == id && !i.IsDeleted);
        }

        public async Task<bool> AddAsync(Ingredient ingredient)
        {
            if (ingredient == null ||
                string.IsNullOrWhiteSpace(ingredient.Name))
            {
                return false;
            }

            var normalizedName = ingredient.Name.Trim().ToLower();

            var exists = await _context.Ingredients
                .AnyAsync(i =>
                    !i.IsDeleted &&
                    i.Name.ToLower() == normalizedName);

            if (exists)
            {
                return false;
            }

            ingredient.Name = ingredient.Name.Trim();
            ingredient.Unit = string.IsNullOrWhiteSpace(ingredient.Unit)
                ? null
                : ingredient.Unit.Trim();

            ingredient.IsDeleted = false;

            await _context.Ingredients.AddAsync(ingredient);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Ingredient ingredient)
        {
            if (ingredient == null ||
                string.IsNullOrWhiteSpace(ingredient.Name))
            {
                return false;
            }

            var existingIngredient = await _context.Ingredients
                .FirstOrDefaultAsync(i =>
                    i.Id == ingredient.Id && !i.IsDeleted);

            if (existingIngredient == null)
            {
                return false;
            }

            var normalizedName = ingredient.Name.Trim().ToLower();

            var exists = await _context.Ingredients
                .AnyAsync(i =>
                    !i.IsDeleted &&
                    i.Id != ingredient.Id &&
                    i.Name.ToLower() == normalizedName);

            if (exists)
            {
                return false;
            }

            existingIngredient.Name = ingredient.Name.Trim();

            existingIngredient.Unit =
                string.IsNullOrWhiteSpace(ingredient.Unit)
                    ? null
                    : ingredient.Unit.Trim();

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ingredient = await _context.Ingredients
                .FirstOrDefaultAsync(i =>
                    i.Id == id && !i.IsDeleted);

            if (ingredient == null)
            {
                return false;
            }

            ingredient.IsDeleted = true;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
