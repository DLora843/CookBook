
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

            // 1. Добавяне на категории
            var categories = new[]
            {
                new Category
                {
                    Name = "Салати",
                    Description = "Свежи и вкусни салати."
                },
                new Category
                {
                    Name = "Супи",
                    Description = "Традиционни и домашни супи."
                },
                new Category
                {
                    Name = "Основни ястия",
                    Description = "Разнообразни основни ястия."
                },
                new Category
                {
                    Name = "Десерти",
                    Description = "Домашни сладкиши и десерти."
                }
            };

            foreach (var category in categories)
            {
                var exists = await context.Categories
                    .AnyAsync(c =>
                        !c.IsDeleted &&
                        c.Name.ToLower() == category.Name.ToLower());

                if (!exists)
                {
                    context.Categories.Add(category);
                }
            }

            await context.SaveChangesAsync();

            // 2. Зареждане на активните категории
            var activeCategories = await context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var categoryIds = activeCategories
                .GroupBy(
                    c => c.Name,
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group.First().Id,
                    StringComparer.OrdinalIgnoreCase);

            // Проверка дали всички необходими категории съществуват
            var requiredCategories = new[]
            {
                "Салати",
                "Супи",
                "Основни ястия",
                "Десерти"
            };

            foreach (var categoryName in requiredCategories)
            {
                if (!categoryIds.ContainsKey(categoryName))
                {
                    throw new InvalidOperationException(
                        $"Липсва активна категория: {categoryName}");
                }
            }

            // 3. Начални рецепти
            var recipes = new[]
            {
                new Recipe
                {
                    Title = "Шопска салата",
                    Description = "Традиционна българска салата с домати, краставици, чушки и сирене.",
                    Instructions = "Измийте и нарежете доматите, краставиците и чушките. Добавете нарязания лук и натрошеното сирене. Разбъркайте и сервирайте.",
                    PreparationTimeMinutes = 15,
                    Servings = 2,
                    CategoryId = categoryIds["Салати"]
                },
                new Recipe
                {
                    Title = "Домашна баница",
                    Description = "Вкусна домашна баница със сирене и готови кори.",
                    Instructions = "Разбийте яйцата и добавете натрошеното сирене и киселото мляко. Наредете корите с плънката и печете до златист цвят.",
                    PreparationTimeMinutes = 50,
                    Servings = 6,
                    CategoryId = categoryIds["Основни ястия"]
                },
                new Recipe
                {
                    Title = "Пухкави домашни палачинки",
                    Description = "Лесни и пухкави палачинки за вкусна закуска.",
                    Instructions = "Смесете брашното, яйцата, киселото мляко и захарта. Разбъркайте до гладка смес. Изпечете палачинките от двете страни в загрят тиган.",
                    PreparationTimeMinutes = 25,
                    Servings = 4,
                    CategoryId = categoryIds["Десерти"]
                },
                new Recipe
                {
                    Title = "Крем супа от картофи",
                    Description = "Нежна домашна крем супа от картофи, моркови и масло.",
                    Instructions = "Обелете и нарежете картофите, морковите и лука. Сварете зеленчуците до омекване. Добавете маслото и пасирайте до гладка консистенция.",
                    PreparationTimeMinutes = 35,
                    Servings = 4,
                    CategoryId = categoryIds["Супи"]
                },
                new Recipe
                {
                    Title = "Домашна пица",
                    Description = "Домашна пица с ароматно тесто, домати и сирене.",
                    Instructions = "Пригответе тесто от брашно, вода и олио. Разточете го, добавете доматите и сиренето. Печете в предварително загрята фурна до готовност.",
                    PreparationTimeMinutes = 60,
                    Servings = 4,
                    CategoryId = categoryIds["Основни ястия"]
                },
                new Recipe
                {
                    Title = "Пилешка супа",
                    Description = "Класическа домашна пилешка супа със зеленчуци.",
                    Instructions = "Сварете пилешкото месо. Добавете нарязаните моркови, картофи и лук. Варете до омекване на зеленчуците и готовност на месото.",
                    PreparationTimeMinutes = 45,
                    Servings = 5,
                    CategoryId = categoryIds["Супи"]
                },
                new Recipe
                {
                    Title = "Шоколадов кекс",
                    Description = "Ароматен домашен шоколадов кекс с какао и масло.",
                    Instructions = "Разбийте яйцата със захарта. Добавете брашното, какаото и разтопеното масло. Изсипете сместа във форма и печете до готовност.",
                    PreparationTimeMinutes = 45,
                    Servings = 8,
                    CategoryId = categoryIds["Десерти"]
                }
            };

            // 4. Добавяне на рецепти, ако липсват
            foreach (var recipe in recipes)
            {
                var exists = await context.Recipes
                    .AnyAsync(r =>
                        !r.IsDeleted &&
                        r.Title.ToLower() == recipe.Title.ToLower());

                if (!exists)
                {
                    context.Recipes.Add(recipe);
                }
            }

            await context.SaveChangesAsync();

            // 5. Добавяне на съставки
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
                        !i.IsDeleted &&
                        i.Name.ToLower() == ingredient.Name.ToLower());

                if (!exists)
                {
                    context.Ingredients.Add(ingredient);
                }
            }

            await context.SaveChangesAsync();

            // 6. Зареждане на активните съставки
            var activeIngredients = await context.Ingredients
                .Where(i => !i.IsDeleted)
                .ToListAsync();

            var ingredientIds = activeIngredients
                .GroupBy(
                    i => i.Name,
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group.First().Id,
                    StringComparer.OrdinalIgnoreCase);

            // 7. Зареждане на активните рецепти
            var seededRecipes = await context.Recipes
                .Where(r => !r.IsDeleted)
                .ToListAsync();

            // 8. Съставки за всяка рецепта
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

            // 9. Свързване на съставките с рецептите
            foreach (var recipe in seededRecipes)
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
