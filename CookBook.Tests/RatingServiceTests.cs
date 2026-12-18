
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Tests
{
    public class RatingServiceTests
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
                }
            );

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnRatingsForSelectedRecipe()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.AddRange(
                new Rating { Id = 1, RecipeId = 1, UserId = "user1", Value = 5 },
                new Rating { Id = 2, RecipeId = 1, UserId = "user2", Value = 4 },
                new Rating { Id = 3, RecipeId = 2, UserId = "user3", Value = 3 }
            );

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = (await service.GetAllAsync(1)).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, rating => Assert.Equal(1, rating.RecipeId));
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnRatingsInDescendingDateOrder()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.AddRange(
                new Rating
                {
                    Id = 1,
                    RecipeId = 1,
                    UserId = "user1",
                    Value = 3,
                    CreatedOn = new DateTime(2026, 1, 1)
                },
                new Rating
                {
                    Id = 2,
                    RecipeId = 1,
                    UserId = "user2",
                    Value = 5,
                    CreatedOn = new DateTime(2026, 2, 1)
                }
            );

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = (await service.GetAllAsync(1)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("user2", result[0].UserId);
            Assert.Equal("user1", result[1].UserId);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenNoRatingsExist()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.GetAllAsync(1);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAverageAsync_ShouldReturnAverageRating()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.AddRange(
                new Rating
                {
                    Id = 1,
                    RecipeId = 1,
                    UserId = "user1",
                    Value = 5
                },
                new Rating
                {
                    Id = 2,
                    RecipeId = 1,
                    UserId = "user2",
                    Value = 3
                }
            );

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.GetAverageAsync(1);

            Assert.Equal(4.0, result);
        }

        [Fact]
        public async Task GetAverageAsync_ShouldReturnZero_WhenNoRatingsExist()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.GetAverageAsync(1);

            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCountAsync_ShouldReturnNumberOfRatings()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.AddRange(
                new Rating
                {
                    Id = 1,
                    RecipeId = 1,
                    UserId = "user1",
                    Value = 5
                },
                new Rating
                {
                    Id = 2,
                    RecipeId = 1,
                    UserId = "user2",
                    Value = 3
                }
            );

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.GetCountAsync(1);

            Assert.Equal(2, result);
        }

        [Fact]
        public async Task GetCountAsync_ShouldReturnZero_WhenNoRatingsExist()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.GetCountAsync(1);

            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetUserAsync_ShouldReturnUsersRating()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.Add(new Rating
            {
                Id = 1,
                RecipeId = 1,
                UserId = "user1",
                Value = 5
            });

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.GetUserAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal(5, result.Value);
        }

        [Fact]
        public async Task GetUserAsync_ShouldReturnNull_WhenRatingDoesNotExist()
        {
            using var context = CreateContext();

            var service = new RatingService(context);

            var result = await service.GetUserAsync(1, "user1");

            Assert.Null(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetUserAsync_ShouldReturnNull_WhenUserIdIsEmpty(string userId)
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.GetUserAsync(1, userId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserAsync_ShouldReturnNull_WhenRecipeIsDeleted()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.Add(new Rating
            {
                Id = 1,
                RecipeId = 2,
                UserId = "user1",
                Value = 5
            });

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.GetUserAsync(2, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task AddOrUpdateAsync_ShouldAddNewRating()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.AddOrUpdateAsync(1, "user1", 5);

            Assert.True(result);
            Assert.Equal(1, await context.Ratings.CountAsync());
            Assert.Equal(5, (await context.Ratings.FirstAsync()).Value);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public async Task AddOrUpdateAsync_ShouldRejectInvalidValue(int value)
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.AddOrUpdateAsync(1, "user1", value);

            Assert.False(result);
            Assert.Empty(await context.Ratings.ToListAsync());
        }

        [Fact]
        public async Task AddOrUpdateAsync_ShouldRejectDeletedRecipe()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.AddOrUpdateAsync(2, "user1", 4);

            Assert.False(result);
            Assert.Empty(await context.Ratings.ToListAsync());
        }

        [Fact]
        public async Task AddOrUpdateAsync_ShouldReturnFalse_WhenRecipeDoesNotExist()
        {
            using var context = CreateContext();

            var service = new RatingService(context);

            var result = await service.AddOrUpdateAsync(999, "user1", 4);

            Assert.False(result);
            Assert.Empty(await context.Ratings.ToListAsync());
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task AddOrUpdateAsync_ShouldRejectEmptyUserId(string userId)
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new RatingService(context);

            var result = await service.AddOrUpdateAsync(1, userId, 5);

            Assert.False(result);
            Assert.Empty(await context.Ratings.ToListAsync());
        }

        [Fact]
        public async Task AddOrUpdateAsync_ShouldUpdateExistingRating()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var oldDate = DateTime.UtcNow.AddDays(-1);

            context.Ratings.Add(new Rating
            {
                Id = 1,
                RecipeId = 1,
                UserId = "user1",
                Value = 2,
                CreatedOn = oldDate
            });

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.AddOrUpdateAsync(1, "user1", 5);

            var updatedRating = await context.Ratings.FirstAsync();

            Assert.True(result);
            Assert.Equal(5, updatedRating.Value);
            Assert.True(updatedRating.CreatedOn > oldDate);
            Assert.Equal(1, await context.Ratings.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteUsersRating()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.Add(new Rating
            {
                Id = 1,
                RecipeId = 1,
                UserId = "user1",
                Value = 5
            });

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.DeleteAsync(1, "user1");

            Assert.True(result);
            Assert.Empty(await context.Ratings.ToListAsync());
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenRatingDoesNotExist()
        {
            using var context = CreateContext();

            var service = new RatingService(context);

            var result = await service.DeleteAsync(1, "user1");

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldNotDeleteRatingOfAnotherUser()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.Add(new Rating
            {
                Id = 1,
                RecipeId = 1,
                UserId = "user1",
                Value = 5
            });

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.DeleteAsync(1, "user2");

            Assert.False(result);
            Assert.Equal(1, await context.Ratings.CountAsync());

            var rating = await context.Ratings.SingleAsync();

            Assert.Equal("user1", rating.UserId);
            Assert.Equal(5, rating.Value);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task DeleteAsync_ShouldReturnFalse_WhenUserIdIsEmpty(string userId)
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Ratings.Add(new Rating
            {
                Id = 1,
                RecipeId = 1,
                UserId = "user1",
                Value = 5
            });

            await context.SaveChangesAsync();

            var service = new RatingService(context);

            var result = await service.DeleteAsync(1, userId);

            Assert.False(result);
            Assert.Single(await context.Ratings.ToListAsync());
        }
    }
}
