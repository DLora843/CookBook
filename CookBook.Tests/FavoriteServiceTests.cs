
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Tests
{
    public class FavoriteServiceTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static async Task SeedRecipe(ApplicationDbContext context)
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
                    Description = "Традиционна салата",
                    Instructions = "Нарежете зеленчуците.",
                    PreparationTimeMinutes = 15,
                    Servings = 2,
                    CategoryId = 1,
                    Category = category
                },
                new Recipe
                {
                    Id = 2,
                    Title = "Изтрита рецепта",
                    Description = "Изтрита рецепта",
                    Instructions = "Няма значение.",
                    PreparationTimeMinutes = 20,
                    Servings = 2,
                    CategoryId = 1,
                    Category = category,
                    IsDeleted = true
                },
                new Recipe
                {
                    Id = 3,
                    Title = "Зелена салата",
                    Description = "Свежа салата",
                    Instructions = "Смесете продуктите.",
                    PreparationTimeMinutes = 10,
                    Servings = 2,
                    CategoryId = 1,
                    Category = category
                }
            );

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyFavoritesOfSelectedUser()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.AddRange(
                new Favorite
                {
                    Id = 1,
                    UserId = "user1",
                    RecipeId = 1
                },
                new Favorite
                {
                    Id = 2,
                    UserId = "user2",
                    RecipeId = 1
                }
            );

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = (await service.GetAllAsync("user1")).ToList();

            Assert.Single(result);
            Assert.Equal("user1", result[0].UserId);
            Assert.NotNull(result[0].Recipe);
            Assert.NotNull(result[0].Recipe.Category);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenUserHasNoFavorites()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new FavoriteService(context);

            var result = await service.GetAllAsync("user1");

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldNotReturnFavoritesOfDeletedRecipes()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.AddRange(
                new Favorite
                {
                    Id = 1,
                    UserId = "user1",
                    RecipeId = 1
                },
                new Favorite
                {
                    Id = 2,
                    UserId = "user1",
                    RecipeId = 2
                }
            );

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = (await service.GetAllAsync("user1")).ToList();

            Assert.Single(result);
            Assert.Equal(1, result[0].RecipeId);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnFavoritesInDescendingDateOrder()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.AddRange(
                new Favorite
                {
                    Id = 1,
                    UserId = "user1",
                    RecipeId = 1,
                    AddedOn = new DateTime(2026, 1, 1)
                },
                new Favorite
                {
                    Id = 2,
                    UserId = "user1",
                    RecipeId = 3,
                    AddedOn = new DateTime(2026, 2, 1)
                }
            );

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = (await service.GetAllAsync("user1")).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(3, result[0].RecipeId);
            Assert.Equal(1, result[1].RecipeId);
        }

        [Fact]
        public async Task GetAllAsync_ShouldNotReturnFavoritesOfAnotherUser()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.Add(new Favorite
            {
                Id = 1,
                UserId = "user2",
                RecipeId = 1
            });

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = await service.GetAllAsync("user1");

            Assert.Empty(result);
        }

        [Fact]
        public async Task AddAsync_ShouldAddFavorite_WhenRecipeExists()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new FavoriteService(context);

            var result = await service.AddAsync("user1", 1);

            Assert.True(result);
            Assert.Equal(1, await context.Favorites.CountAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldReturnFalse_WhenRecipeDoesNotExist()
        {
            using var context = CreateContext();

            var service = new FavoriteService(context);

            var result = await service.AddAsync("user1", 999);

            Assert.False(result);
            Assert.Empty(await context.Favorites.ToListAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldReturnFalse_WhenRecipeIsDeleted()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new FavoriteService(context);

            var result = await service.AddAsync("user1", 2);

            Assert.False(result);
            Assert.Empty(await context.Favorites.ToListAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldReturnFalse_WhenFavoriteAlreadyExists()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.Add(new Favorite
            {
                Id = 1,
                UserId = "user1",
                RecipeId = 1
            });

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = await service.AddAsync("user1", 1);

            Assert.False(result);
            Assert.Equal(1, await context.Favorites.CountAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldAllowDifferentUsersToFavoriteSameRecipe()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new FavoriteService(context);

            var firstResult = await service.AddAsync("user1", 1);
            var secondResult = await service.AddAsync("user2", 1);

            Assert.True(firstResult);
            Assert.True(secondResult);
            Assert.Equal(2, await context.Favorites.CountAsync());
        }

        [Fact]
        public async Task RemoveAsync_ShouldRemoveFavorite()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.Add(new Favorite
            {
                Id = 1,
                UserId = "user1",
                RecipeId = 1
            });

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = await service.RemoveAsync("user1", 1);

            Assert.True(result);
            Assert.Empty(await context.Favorites.ToListAsync());
        }

        [Fact]
        public async Task RemoveAsync_ShouldReturnFalse_WhenFavoriteDoesNotExist()
        {
            using var context = CreateContext();

            var service = new FavoriteService(context);

            var result = await service.RemoveAsync("user1", 999);

            Assert.False(result);
        }

        [Fact]
        public async Task RemoveAsync_ShouldNotRemoveFavoriteOfAnotherUser()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Favorites.Add(new Favorite
            {
                Id = 1,
                UserId = "user1",
                RecipeId = 1
            });

            await context.SaveChangesAsync();

            var service = new FavoriteService(context);

            var result = await service.RemoveAsync("user2", 1);

            Assert.False(result);
            Assert.Equal(1, await context.Favorites.CountAsync());

            var favorite = await context.Favorites.SingleAsync();

            Assert.Equal("user1", favorite.UserId);
        }
    }
}
