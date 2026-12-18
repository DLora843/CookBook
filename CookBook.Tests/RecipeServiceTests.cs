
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

            context.Ingredients.AddRange(
                new Ingredient
                {
                    Id = 1,
                    Name = "Брашно",
                    Unit = "г"
                },
                new Ingredient
                {
                    Id = 2,
                    Name = "Захар",
                    Unit = "г"
                },
                new Ingredient
                {
                    Id = 3,
                    Name = "Сол",
                    Unit = "г"
                },
                new Ingredient
                {
                    Id = 4,
                    Name = "Изтрита съставка",
                    Unit = "г",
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
        public async Task AddAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var recipe = new Recipe
            {
                Title = "Тестова рецепта",
                Description = "Описание",
                Instructions = "Инструкции",
                PreparationTimeMinutes = 20,
                Servings = 2,
                CategoryId = 999
            };

            var result = await service.AddAsync(recipe);

            Assert.False(result);
            Assert.Equal(3, await context.Recipes.CountAsync());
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
        public async Task UpdateAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var recipe = await context.Recipes.FindAsync(1);
            Assert.NotNull(recipe);

            recipe.CategoryId = 999;

            var result = await service.UpdateAsync(recipe);

            Assert.False(result);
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

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenRecipeIsAlreadyDeleted()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.DeleteAsync(3);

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

        // ТЕСТОВЕ ЗА СЪСТАВКИ

        [Fact]
        public async Task GetValidIngredientsAsync_ShouldReturnIngredients_WhenAllIdsAreValid()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetValidIngredientsAsync(new[] { 1, 2 });

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, ingredient => ingredient.Name == "Брашно");
            Assert.Contains(result, ingredient => ingredient.Name == "Захар");
        }

        [Fact]
        public async Task GetValidIngredientsAsync_ShouldReturnNull_WhenIdsAreEmpty()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetValidIngredientsAsync(
                Array.Empty<int>());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetValidIngredientsAsync_ShouldReturnNull_WhenIdIsNotPositive()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetValidIngredientsAsync(new[] { 0 });

            Assert.Null(result);
        }

        [Fact]
        public async Task GetValidIngredientsAsync_ShouldReturnNull_WhenIdsAreDuplicated()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetValidIngredientsAsync(new[] { 1, 1 });

            Assert.Null(result);
        }

        [Fact]
        public async Task GetValidIngredientsAsync_ShouldReturnNull_WhenIngredientDoesNotExist()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetValidIngredientsAsync(new[] { 999 });

            Assert.Null(result);
        }

        [Fact]
        public async Task GetValidIngredientsAsync_ShouldReturnNull_WhenIngredientIsDeleted()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetValidIngredientsAsync(new[] { 4 });

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateRecipeIngredientsAsync_ShouldUpdateAddAndRemoveIngredients()
        {
            using var context = CreateContext();
            await SeedData(context);

            context.RecipeIngredients.AddRange(
                new RecipeIngredient
                {
                    RecipeId = 1,
                    IngredientId = 1,
                    Quantity = 300,
                    Unit = "г"
                },
                new RecipeIngredient
                {
                    RecipeId = 1,
                    IngredientId = 3,
                    Quantity = 5,
                    Unit = "г"
                });

            await context.SaveChangesAsync();

            var service = new RecipeService(context);

            var recipe = await service.GetByIdAsync(1);
            Assert.NotNull(recipe);

            var newIngredients = new List<RecipeIngredient>
            {
                new RecipeIngredient
                {
                    IngredientId = 1,
                    Quantity = 350,
                    Unit = "г"
                },
                new RecipeIngredient
                {
                    IngredientId = 2,
                    Quantity = 100,
                    Unit = "г"
                }
            };

            var result = await service.UpdateRecipeIngredientsAsync(
                recipe,
                newIngredients);

            Assert.True(result);

            var savedIngredients = await context.RecipeIngredients
                .Where(ri => ri.RecipeId == 1)
                .OrderBy(ri => ri.IngredientId)
                .ToListAsync();

            Assert.Equal(2, savedIngredients.Count);

            var flour = savedIngredients
                .Single(ri => ri.IngredientId == 1);

            Assert.Equal(350, flour.Quantity);

            var sugar = savedIngredients
                .Single(ri => ri.IngredientId == 2);

            Assert.Equal(100, sugar.Quantity);

            Assert.DoesNotContain(
                savedIngredients,
                ri => ri.IngredientId == 3);
        }

        [Fact]
        public async Task UpdateRecipeIngredientsAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var recipe = await context.Recipes.FindAsync(1);
            Assert.NotNull(recipe);

            recipe.CategoryId = 999;

            var result = await service.UpdateRecipeIngredientsAsync(
                recipe,
                new List<RecipeIngredient>
                {
                    new RecipeIngredient
                    {
                        IngredientId = 1,
                        Quantity = 100,
                        Unit = "г"
                    }
                });

            Assert.False(result);
        }

        // ДОПЪЛНИТЕЛНИ ТЕСТОВЕ

        [Fact]
        public async Task GetAvailableIngredientsAsync_ShouldReturnOnlyActiveIngredients()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.GetAvailableIngredientsAsync()).ToList();

            Assert.Equal(3, result.Count);
            Assert.All(result, ingredient => Assert.False(ingredient.IsDeleted));
            Assert.Equal(
                new[] { "Брашно", "Захар", "Сол" },
                result.Select(i => i.Name).ToArray());
        }

        [Fact]
        public async Task FilterAsync_ShouldFilterBySearchAndCategory()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.FilterAsync("Шопска", 1)).ToList();

            Assert.Single(result);
            Assert.Equal("Шопска салата", result[0].Title);
        }

        [Fact]
        public async Task GetFilteredPageAsync_ShouldNormalizeInvalidPageAndPageSize()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = (await service.GetFilteredPageAsync(
                null, null, 0, 0)).ToList();

            Assert.Single(result);
        }

        [Fact]
        public async Task GetFilteredPageAsync_ShouldUseIdAsSecondarySortOrder()
        {
            using var context = CreateContext();
            await SeedData(context);

            var sameDate = new DateTime(2026, 1, 1);

            foreach (var recipe in context.Recipes.Where(r => !r.IsDeleted))
            {
                recipe.CreatedOn = sameDate;
            }

            await context.SaveChangesAsync();

            var service = new RecipeService(context);

            var result = (await service.GetFilteredPageAsync(
                null, null, 1, 2)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].Id);
            Assert.Equal(1, result[1].Id);
        }

        [Fact]
        public async Task GetFilteredCountAsync_ShouldIgnoreNonPositiveCategoryId()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var result = await service.GetFilteredCountAsync(null, 0);

            Assert.Equal(2, result);
        }

        [Fact]
        public async Task AddAsync_ShouldReturnFalse_WhenCategoryIsDeleted()
        {
            using var context = CreateContext();
            await SeedData(context);

            context.Categories.Add(new Category
            {
                Id = 2,
                Name = "Изтрита категория",
                IsDeleted = true
            });

            await context.SaveChangesAsync();

            var service = new RecipeService(context);

            var recipe = new Recipe
            {
                Title = "Тестова рецепта",
                Description = "Описание",
                Instructions = "Инструкции",
                PreparationTimeMinutes = 20,
                Servings = 2,
                CategoryId = 2
            };

            var result = await service.AddAsync(recipe);

            Assert.False(result);
            Assert.Equal(3, await context.Recipes.CountAsync());
        }

        [Fact]
        public async Task UpdateRecipeIngredientsAsync_ShouldRemoveAllIngredients_WhenListIsEmpty()
        {
            using var context = CreateContext();
            await SeedData(context);

            context.RecipeIngredients.Add(new RecipeIngredient
            {
                RecipeId = 1,
                IngredientId = 1,
                Quantity = 200,
                Unit = "г"
            });

            await context.SaveChangesAsync();

            var service = new RecipeService(context);

            var recipe = await service.GetByIdAsync(1);
            Assert.NotNull(recipe);

            var result = await service.UpdateRecipeIngredientsAsync(
                recipe,
                new List<RecipeIngredient>());

            Assert.True(result);

            var savedIngredients = await context.RecipeIngredients
                .Where(ri => ri.RecipeId == 1)
                .ToListAsync();

            Assert.Empty(savedIngredients);
        }

        [Fact]
        public async Task UpdateRecipeIngredientsAsync_ShouldUpdateDetachedRecipe()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new RecipeService(context);

            var recipe = new Recipe
            {
                Id = 1,
                Title = "Променена рецепта",
                Description = "Ново описание",
                Instructions = "Нови инструкции",
                PreparationTimeMinutes = 25,
                Servings = 3,
                CategoryId = 1
            };

            context.ChangeTracker.Clear();

            var result = await service.UpdateRecipeIngredientsAsync(
                recipe,
                new List<RecipeIngredient>());

            Assert.True(result);

            var savedRecipe = await context.Recipes
                .AsNoTracking()
                .SingleAsync(r => r.Id == 1);

            Assert.Equal("Променена рецепта", savedRecipe.Title);
            Assert.Equal("Ново описание", savedRecipe.Description);
        }
    }
}
