
using CookBook.Data;
using CookBook.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Web.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider)
        {
            var context = serviceProvider
                .GetRequiredService<ApplicationDbContext>();

            var ingredients = new[]
            {
                new Ingredient { Name = "Домати", Unit = "г" },
                new Ingredient { Name = "Краставици", Unit = "г" },
                new Ingredient { Name = "Чушки", Unit = "бр." },
                new Ingredient { Name = "Сирене", Unit = "г" },
                new Ingredient { Name = "Лук", Unit = "бр." },
                new Ingredient { Name = "Картофи", Unit = "г" },
                new Ingredient { Name = "Моркови", Unit = "бр." },
                new Ingredient { Name = "Масло", Unit = "г" },
                new Ingredient { Name = "Брашно", Unit = "г" },
                new Ingredient { Name = "Яйца", Unit = "бр." },
                new Ingredient { Name = "Кисело мляко", Unit = "г" },
                new Ingredient { Name = "Олио", Unit = "мл" },
                new Ingredient { Name = "Захар", Unit = "г" },
                new Ingredient { Name = "Какао", Unit = "г" },
                new Ingredient { Name = "Ориз", Unit = "г" },
                new Ingredient { Name = "Пилешко месо", Unit = "г" }
            };

            foreach (var ingredient in ingredients)
            {
                var exists = await context.Ingredients
                    .AnyAsync(i =>
                        i.Name.ToLower() == ingredient.Name.ToLower());

                if (!exists)
                {
                    context.Ingredients.Add(ingredient);
                }
            }

            await context.SaveChangesAsync();

            var ingredientIds = await context.Ingredients
                .Where(i => !i.IsDeleted)
                .ToDictionaryAsync(i => i.Name, i => i.Id);

            var recipes = await context.Recipes
                .Where(r => !r.IsDeleted)
                .ToListAsync();

            var recipeIngredients = new Dictionary<string,
                (string Name, decimal Quantity, string Unit)[]>
            {
                ["Шопска салата"] = new[]
                {
                    ("Домати", 300m, "г"),
                    ("Краставици", 200m, "г"),
                    ("Чушки", 1m, "бр."),
                    ("Сирене", 100m, "г"),
                    ("Лук", 1m, "бр.")
                },

                ["Домашна баница"] = new[]
                {
                    ("Яйца", 3m, "бр."),
                    ("Сирене", 200m, "г"),
                    ("Кисело мляко", 200m, "г"),
                    ("Олио", 50m, "мл")
                },

                ["Пухкави домашни палачинки"] = new[]
                {
                    ("Брашно", 200m, "г"),
                    ("Яйца", 2m, "бр."),
                    ("Кисело мляко", 200m, "г"),
                    ("Захар", 30m, "г")
                },

                ["Крем супа от картофи"] = new[]
                {
                    ("Картофи", 500m, "г"),
                    ("Моркови", 2m, "бр."),
                    ("Лук", 1m, "бр."),
                    ("Масло", 30m, "г")
                },

                ["Домашна пица"] = new[]
                {
                    ("Брашно", 300m, "г"),
                    ("Домати", 150m, "г"),
                    ("Сирене", 150m, "г"),
                    ("Олио", 20m, "мл")
                },

                ["Пилешка супа"] = new[]
                {
                    ("Пилешко месо", 300m, "г"),
                    ("Моркови", 2m, "бр."),
                    ("Картофи", 200m, "г"),
                    ("Лук", 1m, "бр.")
                },

                ["Шоколадов кекс"] = new[]
                {
                    ("Брашно", 250m, "г"),
                    ("Яйца", 3m, "бр."),
                    ("Захар", 180m, "г"),
                    ("Какао", 30m, "г"),
                    ("Масло", 100m, "г")
                }
            };

            foreach (var recipe in recipes)
            {
                if (!recipeIngredients.TryGetValue(
                    recipe.Title, out var items))
                {
                    continue;
                }

                foreach (var item in items)
                {
                    if (!ingredientIds.TryGetValue(
                        item.Name, out var ingredientId))
                    {
                        continue;
                    }

                    var exists = await context.RecipeIngredients
                        .AnyAsync(ri =>
                            ri.RecipeId == recipe.Id &&
                            ri.IngredientId == ingredientId);

                    if (!exists)
                    {
                        context.RecipeIngredients.Add(
                            new RecipeIngredient
                            {
                                RecipeId = recipe.Id,
                                IngredientId = ingredientId,
                                Quantity = item.Quantity,
                                Unit = item.Unit
                            });
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
