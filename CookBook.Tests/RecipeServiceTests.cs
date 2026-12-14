using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Tests
{
public class RecipeServiceTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static async Task SeedData(ApplicationDbContext context)
        {
            var category = new Category
            {
                Id = 1,
                Name = "Салати"
            };

            context.Categories.Add(category);

            context.Recipes.AddRange(
                new Recipe
                {
                    Id = 1,
                    Title = "Шопска салата",
                    Description = "Традиционна българска салата",
                    Instructions = "Нарежете зеленчуците.",
                    PreparationTimeMinutes = 15,
                    Servings = 2,
                    CategoryId = 1,
                    Category = category
                },
                new Recipe
                {
                    Id = 2,
                    Title = "Зелена салата",
                    Description = "Свежа зелена салата",
                    Instructions = "Смесете продуктите.",
                    PreparationTimeMinutes = 10,
                    Servings = 2,
                    CategoryId = 1,
                    Category = category
                },
                new Recipe
                {
                    Id = 3,
                    Title = "Изтрита рецепта",
                    Description = "Изтрита рецепта",
                    Instructions = "Няма значение.",
                    PreparationTimeMinutes = 20,
                    Servings = 2,
                    CategoryId = 1,
                    Category = category,
                    IsDeleted = true
                }
            );

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyActiveRecipes()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.GetAllAsync()).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, recipe => Assert.False(recipe.IsDeleted));
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnRecipe_WhenRecipeExists()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Шопска салата", result.Title);
            Assert.NotNull(result.Category);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenRecipeIsDeleted()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetByIdAsync(3);

            Assert.Null(result);
        }

        [Fact]
        public async Task SearchAsync_ShouldFindRecipeByTitle()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.SearchAsync("Шопска")).ToList();

            Assert.Single(result);
            Assert.Equal("Шопска салата", result[0].Title);
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnAllActiveRecipes_WhenSearchIsEmpty()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.SearchAsync(" ")).ToList();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task FilterAsync_ShouldFilterByCategory()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.FilterAsync(null, 1)).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, recipe => Assert.Equal(1, recipe.CategoryId));
        }

        [Fact]
        public async Task AddAsync_ShouldAddRecipe()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var recipe = new Recipe
            {
                Title = "Домашна баница",
                Description = "Вкусна домашна баница",
                Instructions = "Пригответе плънката и изпечете.",
                PreparationTimeMinutes = 45,
                Servings = 6,
                CategoryId = 1
            };

            var result = await service.AddAsync(recipe);

            Assert.True(result);
            Assert.Equal(4, await context.Recipes.CountAsync());
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateRecipe()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var recipe = await context.Recipes.FindAsync(1);
            Assert.NotNull(recipe);

            recipe.Title = "Обновена шопска салата";

            var result = await service.UpdateAsync(recipe);

            Assert.True(result);
            Assert.Equal(
                "Обновена шопска салата",
                (await context.Recipes.FindAsync(1))!.Title);
        }

        [Fact]
        public async Task DeleteAsync_ShouldSoftDeleteRecipe()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.DeleteAsync(1);

            Assert.True(result);

            var recipe = await context.Recipes.FindAsync(1);

            Assert.NotNull(recipe);
            Assert.True(recipe.IsDeleted);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenRecipeDoesNotExist()
        {
            using var context = CreateContext();

            var service = new RecipeService(context);

            var result = await service.DeleteAsync(999);

            Assert.False(result);
        }

        // ТЕСТОВЕ ЗА ПАГИНАЦИЯ

        [Fact]
        public async Task GetFilteredCountAsync_ShouldReturnCorrectCount()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetFilteredCountAsync(null, null);

            Assert.Equal(2, result);
        }

        [Fact]
        public async Task GetFilteredCountAsync_ShouldFilterBySearchAndCategory()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetFilteredCountAsync("Шопска", 1);

            Assert.Equal(1, result);
        }

        [Fact]
        public async Task GetFilteredPageAsync_ShouldReturnOnlyRequestedPage()
        {
            using var context = CreateContext();
            await SeedData(context);

            var recipe1 = await context.Recipes.FindAsync(1);
            var recipe2 = await context.Recipes.FindAsync(2);

            recipe1!.CreatedOn = new DateTime(2026, 1, 1);
            recipe2!.CreatedOn = new DateTime(2026, 1, 2);

            await context.SaveChangesAsync();

            var service = new RecipeService(context);

            var result = await service.GetFilteredPageAsync(null, null, 2, 1);

            Assert.Single(result);
            Assert.Equal("Шопска салата", result.First().Title);
        }

        [Fact]
        public async Task GetFilteredPageAsync_ShouldNotReturnDeletedRecipes()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.GetFilteredPageAsync(null, null, 1, 10))
                .ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, recipe => Assert.False(recipe.IsDeleted));
        }
    }
}