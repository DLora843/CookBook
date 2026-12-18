
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Tests
{
    public class CategoryServiceTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyActiveCategoriesWithoutDuplicates()
        {
            using var context = CreateContext();

            context.Categories.AddRange(
                new Category { Id = 1, Name = "Салати" },
                new Category { Id = 2, Name = "Десерти" },
                new Category { Id = 3, Name = " салати " },
                new Category { Id = 4, Name = "Изтрита", IsDeleted = true }
            );

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = (await service.GetAllAsync()).ToList();

            Assert.Equal(2, result.Count);
            Assert.Contains(result, c => c.Name == "Салати");
            Assert.Contains(result, c => c.Name == "Десерти");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCategory_WhenCategoryExists()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Салати", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenCategoryIsDeleted()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Изтрита",
                IsDeleted = true
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.GetByIdAsync(1);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ShouldAddCategory()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var result = await service.AddAsync(new Category
            {
                Name = "Супи",
                Description = "Различни супи"
            });

            Assert.True(result);
            Assert.Equal(1, await context.Categories.CountAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldRejectDuplicateCategory()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.AddAsync(new Category
            {
                Name = "Салати"
            });

            Assert.False(result);
            Assert.Equal(1, await context.Categories.CountAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldRejectDuplicateCategoryIgnoringCase()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.AddAsync(new Category
            {
                Name = "САЛАТИ"
            });

            Assert.False(result);
            Assert.Equal(1, await context.Categories.CountAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldRejectEmptyCategoryName()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var result = await service.AddAsync(new Category
            {
                Name = "   "
            });

            Assert.False(result);
            Assert.Empty(await context.Categories.ToListAsync());
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateCategory()
        {
            using var context = CreateContext();

            var category = new Category
            {
                Id = 1,
                Name = "Салати"
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            category.Name = "Нови салати";

            var result = await service.UpdateAsync(category);

            Assert.True(result);
            Assert.Equal(
                "Нови салати",
                (await context.Categories.FindAsync(1))!.Name);
        }

        [Fact]
        public async Task UpdateAsync_ShouldRejectDuplicateCategoryName()
        {
            using var context = CreateContext();

            context.Categories.AddRange(
                new Category { Id = 1, Name = "Салати" },
                new Category { Id = 2, Name = "Супи" }
            );

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var category = await context.Categories.FindAsync(2);

            Assert.NotNull(category);

            category.Name = "Салати";

            var result = await service.UpdateAsync(category);

            Assert.False(result);

            var savedCategory = await context.Categories
                .AsNoTracking()
                .FirstAsync(c => c.Id == 2);

            Assert.Equal("Супи", savedCategory.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldSoftDeleteCategory()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.DeleteAsync(1);

            Assert.True(result);

            var category = await context.Categories.FindAsync(1);

            Assert.NotNull(category);
            Assert.True(category.IsDeleted);
        }

        // ДОПЪЛНИТЕЛНИ ТЕСТОВЕ

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenCategoryDoesNotExist()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var result = await service.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnCategoriesInAlphabeticalOrder()
        {
            using var context = CreateContext();

            context.Categories.AddRange(
                new Category { Id = 1, Name = "Супи" },
                new Category { Id = 2, Name = "Десерти" },
                new Category { Id = 3, Name = "Салати" }
            );

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = (await service.GetAllAsync()).ToList();

            Assert.Equal(
                new[] { "Десерти", "Салати", "Супи" },
                result.Select(c => c.Name).ToArray());
        }

        [Fact]
        public async Task AddAsync_ShouldTrimCategoryName()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var result = await service.AddAsync(new Category
            {
                Name = "  Супи  "
            });

            Assert.True(result);

            var savedCategory = await context.Categories.SingleAsync();

            Assert.Equal("Супи", savedCategory.Name);
        }

        [Fact]
        public async Task AddAsync_ShouldAllowNameOfDeletedCategory()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Салати",
                IsDeleted = true
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.AddAsync(new Category
            {
                Name = "Салати"
            });

            Assert.True(result);

            var activeCategories = await context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            Assert.Single(activeCategories);
            Assert.Equal("Салати", activeCategories[0].Name);
        }

        [Fact]
        public async Task AddAsync_ShouldSetIsDeletedToFalse()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var category = new Category
            {
                Name = "Супи",
                IsDeleted = true
            };

            var result = await service.AddAsync(category);

            Assert.True(result);
            Assert.False(category.IsDeleted);
        }

        [Fact]
        public async Task UpdateAsync_ShouldRejectEmptyCategoryName()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var category = await context.Categories.FindAsync(1);

            Assert.NotNull(category);

            category.Name = "   ";

            var result = await service.UpdateAsync(category);

            Assert.False(result);

            var savedCategory = await context.Categories
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.Equal("Салати", savedCategory.Name);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var result = await service.UpdateAsync(new Category
            {
                Id = 999,
                Name = "Нова категория"
            });

            Assert.False(result);
            Assert.Empty(await context.Categories.ToListAsync());
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenCategoryIsDeleted()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Изтрита",
                IsDeleted = true
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.UpdateAsync(new Category
            {
                Id = 1,
                Name = "Променена категория"
            });

            Assert.False(result);

            var savedCategory = await context.Categories
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.Equal("Изтрита", savedCategory.Name);
        }

        [Fact]
        public async Task UpdateAsync_ShouldTrimCategoryName()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.UpdateAsync(new Category
            {
                Id = 1,
                Name = "  Нови салати  ",
                Description = "Ново описание"
            });

            Assert.True(result);

            var savedCategory = await context.Categories
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.Equal("Нови салати", savedCategory.Name);
            Assert.Equal("Ново описание", savedCategory.Description);
        }

        [Fact]
        public async Task UpdateAsync_ShouldAllowKeepingSameCategoryName()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Салати"
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.UpdateAsync(new Category
            {
                Id = 1,
                Name = "Салати"
            });

            Assert.False(result);

            var savedCategory = await context.Categories
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.Equal("Салати", savedCategory.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
        {
            using var context = CreateContext();

            var service = new CategoryService(context);

            var result = await service.DeleteAsync(999);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenCategoryIsAlreadyDeleted()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Изтрита",
                IsDeleted = true
            });

            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.DeleteAsync(1);

            Assert.False(result);
        }
    }
}
