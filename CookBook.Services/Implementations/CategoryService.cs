
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Id)
                .ToListAsync();

            return categories
                .GroupBy(c => c.Name.Trim().ToLower())
                .Select(g => g.First())
                .OrderBy(c => c.Name)
                .ToList();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Recipes)
                .FirstOrDefaultAsync(c =>
                    c.Id == id && !c.IsDeleted);
        }

        public async Task<bool> AddAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return false;
            }

            var normalizedName = category.Name.Trim().ToLower();

            var exists = await _context.Categories
                .AnyAsync(c =>
                    !c.IsDeleted &&
                    c.Name.ToLower() == normalizedName);

            if (exists)
            {
                return false;
            }

            category.Name = category.Name.Trim();
            category.IsDeleted = false;

            await _context.Categories.AddAsync(category);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return false;
            }

            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == category.Id && !c.IsDeleted);

            if (existingCategory == null)
            {
                return false;
            }

            var normalizedName = category.Name.Trim().ToLower();

            var exists = await _context.Categories
                .AnyAsync(c =>
                    !c.IsDeleted &&
                    c.Id != category.Id &&
                    c.Name.ToLower() == normalizedName);

            if (exists)
            {
                return false;
            }

            existingCategory.Name = category.Name.Trim();
            existingCategory.Description = category.Description;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == id && !c.IsDeleted);

            if (category == null)
            {
                return false;
            }

            category.IsDeleted = true;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}

