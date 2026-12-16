# ASP.NET Advanced Individual Project – CookBook Recipe Management Web Application

## About

CookBook is an ASP.NET Core MVC web application for sharing and managing cooking recipes.

Users can browse recipes, search and filter them by category, view preparation instructions and ingredients, add recipes to their favorites, leave comments, and rate recipes.

The application also provides an administrator area for managing recipes and categories.

## Technologies

- C#
- .NET 8
- ASP.NET Core MVC
- Entity Framework Core 8
- Microsoft SQL Server
- ASP.NET Core Identity
- Razor Views
- Bootstrap
- xUnit
- Entity Framework Core InMemory Provider
- Coverlet
- ReportGenerator

## Main Features

### Recipe Management

- Browse available recipes.
- Search recipes by title.
- Filter recipes by category.
- Paginate recipe listings.
- View recipe descriptions and preparation instructions.
- View preparation time and number of servings.
- View required ingredients, quantities, and units.
- Create recipes as an authenticated user.
- Recipe owners can edit and delete their own recipes.
- Administrators can edit and delete recipes.

### Categories

- Browse recipe categories.
- Administrators can create, edit, and delete categories.

### Ingredients

- Store ingredients and their measurement units.
- Associate ingredients with recipes through the RecipeIngredient entity.
- Display ingredient quantities and measurement units on recipe details pages.

### User Interaction

- Add recipes to favorites.
- Rate recipes.
- Add comments to recipes.
- Display comment authors.
- Allow users to delete their own comments.
- Allow administrators to delete comments.

### Authentication and Authorization

- ASP.NET Core Identity authentication.
- User and Administrator roles.
- Role-based access to administrative functionality.
- Recipe creation associated with the authenticated user.
- Recipe ownership checks for editing and deleting recipes.
- Recipe and Category forms use dedicated ViewModels to limit overposting.

### Error Handling

- Custom error handling.
- Custom 404 Not Found page.
- HTTP status code handling.

### Data Management

- Soft deletion for supported entities.
- Initial category and recipe data seeding.
- Initial ingredient data seeding.
- Initial recipe-ingredient relationship seeding.
- Identity role and optional administrator seeding.

## Project Structure

```text
CookBook
│
├── CookBook.Data
│   ├── Data
│   └── Models
│
├── CookBook.Services
│   ├── Interfaces
│   └── Implementations
│
├── CookBook.Tests
│   ├── RecipeServiceTests.cs
│   ├── CategoryServiceTests.cs
│   ├── CommentServiceTests.cs
│   ├── FavoriteServiceTests.cs
│   └── RatingServiceTests.cs
│
├── CookBook.Web
│   ├── Areas
│   │   └── Admin
│   ├── Controllers
│   ├── Data
│   ├── ViewModels
│   ├── Views
│   └── wwwroot
│
├── CookBook.sln
└── README.md
```

## Architecture and Services

The application follows a layered structure.

### CookBook.Data

Contains the Entity Framework Core database context and domain entities.

The main entities are:

- Category
- Recipe
- Ingredient
- RecipeIngredient
- Comment
- Rating
- Favorite

### CookBook.Services

Contains service interfaces and their implementations.

The application uses five services:

- **RecipeService** – handles recipe-related operations.
- **CategoryService** – handles category-related operations.
- **CommentService** – handles comment-related operations, including ownership checks for deletion.
- **FavoriteService** – handles users' favorite recipes.
- **RatingService** – handles recipe ratings.

### CookBook.Web

Contains the MVC application, controllers, Razor views, ViewModels, Identity configuration, and application startup configuration.

### CookBook.Tests

Contains unit tests organized into separate files by service.

## Validation

Data annotations are used to validate domain entities and form ViewModels.

The main validation rules include:

| Entity / ViewModel | Validation |
|---|---|
| Category | Required name, maximum 50 characters; description up to 200 characters |
| Recipe | Required title (100 characters), description (1000 characters), and instructions |
| Recipe | Preparation time: 1–600 minutes |
| Recipe | Servings: 1–50 |
| Recipe | Image URL: maximum 500 characters |
| Comment | Required content, maximum 1000 characters |
| Rating | Value between 1 and 5 |
| Ingredient | Required name, maximum 100 characters; unit up to 50 characters |
| RecipeIngredient | Quantity between 0.01 and 100000; required unit up to 30 characters |

Recipe and Category forms use dedicated ViewModels instead of binding the domain entities directly.

## Database

The application uses Microsoft SQL Server with Entity Framework Core.

The database contains the following main entities:

- Category
- Recipe
- Ingredient
- RecipeIngredient
- Comment
- Rating
- Favorite

The RecipeIngredient entity represents the many-to-many relationship between recipes and ingredients and stores the quantity and measurement unit.

The application uses Entity Framework Core migrations. The migrations assembly is CookBook.Web.

## Initial Data Seeding

The application performs data seeding during startup.

### Identity Seeding

The Identity seeder creates the following roles if they do not already exist:

- User
- Administrator

Administrator account creation is optional and is configured through application configuration:

- SeedAdmin:Email
- SeedAdmin:Password

If either setting is missing, the application logs a message and skips administrator account creation.

If the configured account does not exist, it is created and assigned the Administrator role. If it already exists, the role is assigned when necessary.

Do not store administrator credentials in source control.

### Application Data Seeding

The DataSeeder adds initial application data during startup. It checks for existing records to avoid creating duplicates when the application starts again.

The seeder creates four initial categories when they do not already exist:

- Салати
- Супи
- Основни ястия
- Десерти

It also adds seven sample recipes:

- Шопска салата
- Домашна баница
- Пухкави домашни палачинки
- Крем супа от картофи
- Домашна пица
- Пилешка супа
- Шоколадов кекс

In addition, the seeder adds 16 initial ingredients and 30 recipe-ingredient relationships, including quantities and measurement units.

Existing active categories, recipes, ingredients, and relationships are checked before new records are inserted.

## Testing

The project uses xUnit for unit testing.

Tests are organized into separate files according to the service being tested:

- RecipeServiceTests
- CategoryServiceTests
- CommentServiceTests
- FavoriteServiceTests
- RatingServiceTests

### Latest Verified Test Results:

- Total tests: 49
- Passed: 49
- Failed: 0
- Skipped: 0

### Latest Verified Code Coverage

- Line coverage: 90.23%
- Branch coverage: 83.92%


To run the tests:

```bash
dotnet test
```

To build the solution:

```bash
dotnet build
```

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server
- Entity Framework Core tools

### 1. Clone the repository

```bash
git clone https://github.com/DLora843/CookBook.git
cd CookBook
```

### 2. Open the solution

Open `CookBook.sln` in Visual Studio 2022.

Set `CookBook.Web` as the startup project.

### 3. Configure the database connection

Update the `DefaultConnection` connection string in:

`CookBook.Web/appsettings.json`

Use a connection string appropriate for your local SQL Server installation.

### 4. Configure administrator seeding (optional)

Open a terminal in the project directory and run:

```bash
dotnet user-secrets set "SeedAdmin:Email" "your-admin-email@example.com" --project CookBook.Web
dotnet user-secrets set "SeedAdmin:Password" "your-admin-password" --project CookBook.Web
```

Use your own secure administrator credentials. Do not commit passwords or secrets to Git.

### 5. Apply database migrations

In Visual Studio, open Package Manager Console.

Set the Default project to `CookBook.Web` and execute:

```powershell
Update-Database
```

Alternatively, use the .NET CLI:

```bash
dotnet ef database update --project CookBook.Web --startup-project CookBook.Web
```

### 6. Run the application

Start the application using Visual Studio or execute:

```bash
dotnet run --project CookBook.Web
```

## Author

ASP.NET Advanced Individual Project – October 2026.

## License

This project was created for educational purposes.