
# ASP.NET Advanced Individual Project – CookBook

A Recipe Management and Sharing Web Application built with ASP.NET Core MVC.

## About the Project

CookBook is an ASP.NET Core MVC web application that allows users to create, browse, manage, and share cooking recipes.

Users can explore recipes, search by title, filter by category, view detailed preparation instructions and required ingredients, save favorite recipes, add comments, and rate recipes.

The application includes an administrative area where administrators can manage recipes and categories.

The project follows a layered architecture and uses Entity Framework Core for database operations and ASP.NET Core Identity for authentication and authorization.

## Technologies Used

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

### 1. Recipe Management

- Browse all available recipes.
- Search recipes by title.
- Filter recipes by category.
- Navigate recipes using pagination.
- View recipe descriptions and preparation instructions.
- View preparation time and number of servings.
- View required ingredients, quantities, and measurement units.
- Create recipes as an authenticated user.
- Edit and delete recipes as their owner.
- Administrators can manage all recipes.

### 2. Categories

- Browse available recipe categories.
- Administrators can create categories.
- Administrators can edit existing categories.
- Administrators can delete categories.

### 3. Ingredients

- Manage ingredients and their measurement units.
- Associate ingredients with recipes through the RecipeIngredient entity.
- Specify ingredient quantities.
- Display ingredients and quantities on recipe details pages.
- Select ingredients when creating or editing recipes.
- Validate selected ingredients and quantities.

### 4. User Interaction

- Add recipes to favorites.
- Rate recipes.
- Add comments to recipes.
- Display comment authors.
- Allow users to delete their own comments.
- Allow administrators to delete comments.

### 5. Authentication and Authorization

- ASP.NET Core Identity authentication.
- User and Administrator roles.
- Role-based access to administrative functionality.
- Associate newly created recipes with the authenticated user.
- Restrict recipe editing and deletion to the recipe owner or an administrator.
- Protect POST actions with anti-forgery validation.
- Use dedicated ViewModels for recipe and category forms to reduce overposting risks.

### 6. Error Handling

- Custom error handling.
- Custom 404 Not Found page.
- HTTP status code handling.

### 7. Data Management

- Soft deletion for supported entities.
- Initial categories and recipe data seeding.
- Initial ingredient data seeding.
- Initial recipe-ingredient relationship seeding.
- Identity role seeding.
- Optional administrator account seeding.

## Project Architecture

The solution follows a layered architecture.

### CookBook.Data

Contains:

- Entity Framework Core database context.
- Domain models.
- Database relationships and configurations.

Main entities:

- Category
- Recipe
- Ingredient
- RecipeIngredient
- Comment
- Rating
- Favorite

### CookBook.Services

Contains service interfaces and implementations.

The application uses five main services:

- **RecipeService** – manages recipe operations.
- **CategoryService** – manages category operations.
- **CommentService** – manages comments.
- **FavoriteService** – manages favorite recipes.
- **RatingService** – manages recipe ratings.

### CookBook.Web

Contains:

- MVC controllers.
- Razor views.
- ViewModels.
- ASP.NET Core Identity configuration.
- Administrative area.
- Application startup and configuration.
- Data seeding.

### CookBook.Tests

Contains unit tests organized by service:

- RecipeServiceTests
- CategoryServiceTests
- CommentServiceTests
- FavoriteServiceTests
- RatingServiceTests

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

## Validation

The application uses Data Annotations to validate input data in models and ViewModels.

Main validation rules include:

| Entity / ViewModel | Validation |
|---|---|
| Category | Required name, maximum 50 characters |
| Category | Description up to 200 characters |
| Recipe | Required title, maximum 100 characters |
| Recipe | Required description, maximum 1000 characters |
| Recipe | Required preparation instructions |
| Recipe | Preparation time between 1 and 600 minutes |
| Recipe | Servings between 1 and 50 |
| Recipe | Image URL up to 500 characters |
| Comment | Required content, maximum 1000 characters |
| Rating | Value between 1 and 5 |
| Ingredient | Required name, maximum 100 characters |
| Ingredient | Unit up to 50 characters |
| RecipeIngredient | Quantity between 0.01 and 100000 |
| RecipeIngredient | Required unit up to 30 characters |

Recipe and Category forms use dedicated ViewModels instead of binding domain entities directly.

Ingredient selections are additionally validated to ensure that selected ingredients exist, are active, and are not duplicated within a recipe.

## Database

The application uses Microsoft SQL Server and Entity Framework Core 8.

The main database entities are:

- Category
- Recipe
- Ingredient
- RecipeIngredient
- Comment
- Rating
- Favorite

The RecipeIngredient entity represents the many-to-many relationship between recipes and ingredients. It also stores the quantity and measurement unit required by a recipe.

Database schema changes are managed through Entity Framework Core migrations.

The migrations assembly is `CookBook.Web`.

## Initial Data Seeding

The application performs data seeding during startup.

### Identity Seeding

The Identity seeder creates the following roles if they do not already exist:

- User
- Administrator

Administrator account creation is optional and is configured through application configuration:

- `SeedAdmin:Email`
- `SeedAdmin:Password`

If either setting is missing, administrator account creation is skipped.

If the configured account does not exist, it is created and assigned the Administrator role. If it already exists, the role is assigned when necessary.

Administrator credentials must not be stored in source control.

### Application Data Seeding

The DataSeeder inserts initial application data and checks for existing records to avoid duplicate entries.

Four initial categories are provided:

- Салати
- Супи
- Основни ястия
- Десерти

Seven sample recipes are included:

- Шопска салата
- Домашна баница
- Пухкави домашни палачинки
- Крем супа от картофи
- Домашна пица
- Пилешка супа
- Шоколадов кекс

The seeder also provides:

- 16 initial ingredients.
- 30 recipe-ingredient relationships.
- Ingredient quantities and measurement units.

## Testing

The project uses xUnit for unit testing.

Tests are organized into separate files according to the service being tested:

- RecipeServiceTests
- CategoryServiceTests
- CommentServiceTests
- FavoriteServiceTests
- RatingServiceTests

### Latest Verified Test Results

| Result | Count |
|---|---:|
| Total tests | 105 |
| Passed | 105 |
| Failed | 0 |
| Skipped | 0 |

### Latest Verified Code Coverage

| Metric | Coverage |
|---|---:|
| Line coverage | 96.13% |
| Branch coverage | 93.90% |

Coverage is collected using Coverlet.

### Run Tests

```bash
dotnet test
```

### Run Tests with Code Coverage

```bash
dotnet test CookBook.Tests/CookBook.Tests.csproj --collect:"XPlat Code Coverage"
```

### Build the Solution

```bash
dotnet build
```

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server
- Entity Framework Core tools

### 1. Clone the Repository

```bash
git clone https://github.com/DLora843/CookBook.git
cd CookBook
```

### 2. Open the Solution

Open `CookBook.sln` in Visual Studio 2022.

Set `CookBook.Web` as the startup project.

### 3. Configure the Database Connection

Open:

`CookBook.Web/appsettings.json`

Configure the `DefaultConnection` connection string for your local SQL Server installation.

Do not commit passwords or other sensitive connection details.

### 4. Configure Administrator Seeding (Optional)

Open a terminal in the project directory and execute:

```bash
dotnet user-secrets set "SeedAdmin:Email" "your-admin-email@example.com" --project CookBook.Web

dotnet user-secrets set "SeedAdmin:Password" "your-admin-password" --project CookBook.Web
```

Use your own administrator credentials.

User Secrets should be used for local development instead of storing credentials in source control.

### 5. Apply Database Migrations

In Visual Studio, open Package Manager Console.

Set the Default Project to `CookBook.Web` and execute:

```powershell
Update-Database
```

Alternatively, use the .NET CLI:

```bash
dotnet ef database update --project CookBook.Web --startup-project CookBook.Web
```

### 6. Run the Application

Start the application using Visual Studio or execute:

```bash
dotnet run --project CookBook.Web
```

## Author

ASP.NET Advanced Individual Project – October 2026.

## License

This project was created for educational purposes.
