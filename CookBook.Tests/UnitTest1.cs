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

            context.Categories.Add(new Category { Id = 1, Name = "Салати" });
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
        public async Task UpdateAsync_ShouldUpdateCategory()
        {
            using var context = CreateContext();

            var category = new Category { Id = 1, Name = "Салати" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            category.Name = "Нови салати";

            var result = await service.UpdateAsync(category);

            Assert.True(result);
            Assert.Equal("Нови салати", (await context.Categories.FindAsync(1))!.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldSoftDeleteCategory()
        {
            using var context = CreateContext();

            context.Categories.Add(new Category { Id = 1, Name = "Салати" });
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var result = await service.DeleteAsync(1);

            Assert.True(result);

            var category = await context.Categories.FindAsync(1);

            Assert.NotNull(category);
            Assert.True(category.IsDeleted);
        }
    }

    public class CommentServiceTests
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

            context.Recipes.Add(new Recipe
            {
                Id = 1,
                Title = "Шопска салата",
                Description = "Традиционна салата",
                Instructions = "Нарежете зеленчуците.",
                PreparationTimeMinutes = 15,
                Servings = 2,
                CategoryId = 1,
                Category = category
            });

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyActiveCommentsForRecipe()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.AddRange(
                new Comment
                {
                    Id = 1,
                    Content = "Много вкусна рецепта!",
                    RecipeId = 1,
                    UserId = "user1"
                },
                new Comment
                {
                    Id = 2,
                    Content = "Изтрит коментар",
                    RecipeId = 1,
                    UserId = "user2",
                    IsDeleted = true
                },
                new Comment
                {
                    Id = 3,
                    Content = "Друг коментар",
                    RecipeId = 2,
                    UserId = "user3"
                }
            );

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = (await service.GetAllAsync(1)).ToList();

            Assert.Single(result);
            Assert.Equal("Много вкусна рецепта!", result[0].Content);
            Assert.NotNull(result[0].Recipe);
        }

        [Fact]
        public async Task AddAsync_ShouldAddComment_WhenRecipeExists()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new CommentService(context);

            var comment = new Comment
            {
                Content = "Страхотна рецепта!",
                RecipeId = 1,
                UserId = "user1"
            };

            var result = await service.AddAsync(comment);

            Assert.True(result);
            Assert.Equal(1, await context.Comments.CountAsync());
        }

        [Fact]
        public async Task AddAsync_ShouldReturnFalse_WhenRecipeDoesNotExist()
        {
            using var context = CreateContext();

            var service = new CommentService(context);

            var comment = new Comment
            {
                Content = "Моят коментар",
                RecipeId = 999,
                UserId = "user1"
            };

            var result = await service.AddAsync(comment);

            Assert.False(result);
            Assert.Empty(await context.Comments.ToListAsync());
        }

        [Fact]
        public async Task DeleteAsync_ShouldSoftDeleteComment_WhenUserOwnsComment()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.Add(new Comment
            {
                Id = 1,
                Content = "Моят коментар",
                RecipeId = 1,
                UserId = "user1"
            });

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = await service.DeleteAsync(1, "user1", false);

            Assert.True(result);

            var comment = await context.Comments.FindAsync(1);

            Assert.NotNull(comment);
            Assert.True(comment.IsDeleted);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenCommentBelongsToAnotherUser()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.Add(new Comment
            {
                Id = 1,
                Content = "Чужд коментар",
                RecipeId = 1,
                UserId = "user1"
            });

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = await service.DeleteAsync(1, "user2", false);

            Assert.False(result);

            var comment = await context.Comments.FindAsync(1);

            Assert.NotNull(comment);
            Assert.False(comment.IsDeleted);
        }
        [Fact]
        public async Task DeleteAsync_ShouldSoftDeleteComment_WhenUserIsAdministrator()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.Add(new Comment
            {
                Id = 1,
                Content = "Коментар на друг потребител",
                RecipeId = 1,
                UserId = "user1"
            });

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = await service.DeleteAsync(1, "admin", true);

            Assert.True(result);

            var comment = await context.Comments.FindAsync(1);

            Assert.NotNull(comment);
            Assert.True(comment.IsDeleted);
        }

    }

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
    }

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
    }
}