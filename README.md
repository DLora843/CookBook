# CookBook – Recipe Sharing Web Application

## About the Project

CookBook is an ASP.NET Core MVC web application for discovering, creating, and sharing recipes. The application provides a friendly and responsive interface where users can explore recipes, save their favorite dishes, leave comments, and rate recipes.

The project was developed as a final project for the **SoftUni ASP.NET Advanced – October 2026** course.

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- Razor Views
- Bootstrap
- HTML5 and CSS3
- JavaScript
- xUnit
- EF Core InMemory Provider
- Coverlet and ReportGenerator

## Main Features

### Public Area
- Home page with recipe categories.
- Browse all available recipes.
- Search recipes by title.
- Filter recipes by category.
- Pagination.
- View recipe details.
- View preparation time and servings.
- View average recipe ratings.
- Read comments and ratings.

### Registered Users
- User registration and login.
- Create recipes.
- Add recipes to favorites.
- Remove recipes from favorites.
- Comment on recipes.
- Rate recipes.

### Administrator Area
- Restricted administrator dashboard.
- Manage recipes.
- Create, edit, and delete recipes.
- Access protected administrative pages.

### Additional Features
- Role-based authorization.
- Model validation.
- Custom 404 and 500 error pages.
- Responsive design.
- Seeded initial data.
- Dependency Injection.
- Separation of Data, Services, Tests, and Web projects.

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
│
├── CookBook.Web
│   ├── Areas
│   ├── Controllers
│   ├── Views
│   ├── ViewModels
│   └── wwwroot
│
├── CookBook.sln
└── README.md
```

## Database

The application uses Microsoft SQL Server and Entity Framework Core.

Main entities:

- Category
- Recipe
- Ingredient
- RecipeIngredient
- Comment
- Rating
- Favorite

ASP.NET Core Identity is used for user authentication and authorization.

## Testing and Code Coverage

The project includes unit tests written with xUnit.

Latest test results:

- **Total tests:** 44
- **Passed:** 44
- **Failed:** 0
- **Skipped:** 0

Code Coverage results:

| Metric | Result |
|---|---:|
| CookBook.Services Line Coverage | 94.6% |
| CookBook.Services Branch Coverage | 89.2% |
| Overall Line Coverage | 91.6% |

Coverage was measured using Coverlet and ReportGenerator.

## Running the Project

### Requirements
- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server

### Steps

1. Clone the repository.
2. Open `CookBook.sln` in Visual Studio.
3. Configure the SQL Server connection string in `CookBook.Web/appsettings.json`.
4. Apply the Entity Framework migrations.
5. Set `CookBook.Web` as the startup project.
6. Run the application.

## Author

Developed as a SoftUni ASP.NET Advanced course project.

## License

This project was created for educational purposes.