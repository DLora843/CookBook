
using CookBook.Data;
using CookBook.Data.Models;
using CookBook.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Tests
{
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
        public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenNoCommentsExist()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new CommentService(context);

            var result = await service.GetAllAsync(1);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnCommentsInDescendingDateOrder()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.AddRange(
                new Comment
                {
                    Id = 1,
                    Content = "Стар коментар",
                    RecipeId = 1,
                    UserId = "user1",
                    CreatedOn = new DateTime(2026, 1, 1)
                },
                new Comment
                {
                    Id = 2,
                    Content = "Нов коментар",
                    RecipeId = 1,
                    UserId = "user2",
                    CreatedOn = new DateTime(2026, 2, 1)
                }
            );

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = (await service.GetAllAsync(1)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("Нов коментар", result[0].Content);
            Assert.Equal("Стар коментар", result[1].Content);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenRecipeHasNoComments()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.Add(new Comment
            {
                Id = 1,
                Content = "Коментар към друга рецепта",
                RecipeId = 2,
                UserId = "user1"
            });

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = await service.GetAllAsync(1);

            Assert.Empty(result);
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
        public async Task AddAsync_ShouldReturnFalse_WhenRecipeIsDeleted()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var recipe = await context.Recipes.FindAsync(1);

            Assert.NotNull(recipe);

            recipe.IsDeleted = true;
            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = await service.AddAsync(new Comment
            {
                Content = "Коментар към изтрита рецепта",
                RecipeId = 1,
                UserId = "user1"
            });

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

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenCommentDoesNotExist()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            var service = new CommentService(context);

            var result = await service.DeleteAsync(999, "user1", false);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenCommentIsAlreadyDeleted()
        {
            using var context = CreateContext();
            await SeedRecipe(context);

            context.Comments.Add(new Comment
            {
                Id = 1,
                Content = "Вече изтрит коментар",
                RecipeId = 1,
                UserId = "user1",
                IsDeleted = true
            });

            await context.SaveChangesAsync();

            var service = new CommentService(context);

            var result = await service.DeleteAsync(1, "user1", false);

            Assert.False(result);

            var comment = await context.Comments
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.True(comment.IsDeleted);
        }
    }
}
