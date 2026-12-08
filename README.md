
# ASP.NET Advanced Individual Project – CookBook Recipe Management Web Application

## About the Project

CookBook is an ASP.NET Core MVC web application for discovering, creating, managing, and sharing recipes.

The application provides a user-friendly and responsive interface where users can browse recipes, search by title, filter by category, save favorite dishes, leave comments, and rate recipes.

The project was developed as an Individual Project for the **SoftUni ASP.NET Advanced – October 2026** course.

**GitHub Repository:** https://github.com/DLora843/CookBook

---

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8
- Microsoft SQL Server
- ASP.NET Core Identity
- Role-based Authorization
- Razor Views and Partial Views
- Bootstrap
- HTML5 and CSS3
- JavaScript
- Dependency Injection
- xUnit
- EF Core InMemory Provider
- Coverlet
- ReportGenerator

---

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
- Add and remove recipes from favorites.
- Comment on recipes.
- Rate recipes.

### Administrator Area

- Protected administrator dashboard.
- Manage recipes – create, edit, and delete.
- Manage categories – create, edit, and delete.
- Restricted access using the Administrator role.

### Additional Features

- Role-based authentication and authorization.
- Model validation.
- Custom 404 and 500 error pages.
- Responsive user interface.
- Seeded initial data.
- Dependency Injection.
- Search, filtering, and pagination.
- Soft deletion of recipes, categories, and comments.
- Separation of Data, Services, Tests, and Web projects.

---

## Project Structure

```text
CookBook
├── CookBook.Data
│   ├── Data
│   └── Models
├── CookBook.Services
│   ├── Interfaces
│   └── Implementations
├── CookBook.Tests
├── CookBook.Web
│   ├── Areas
│   ├── Controllers
│   ├── Data
│   ├── Models
│   ├── ViewModels
│   ├── Views
│   └── wwwroot
├── CookBook.sln
└── README.md
```

---

## Database

The application uses Microsoft SQL Server and Entity Framework Core Code First.

Main entities:

- Category
- Recipe
- Ingredient
- RecipeIngredient
- Comment
- Rating
- Favorite

ASP.NET Core Identity is used for user authentication and authorization.

The application supports two roles:

- User
- Administrator

---

## Testing and Code Coverage

The project includes unit tests written with xUnit.

Latest verified test results:

- Total tests: 44
- Passed: 44
- Failed: 0
- Skipped: 0

### Code Coverage

- CookBook.Services Line Coverage: 94.6%
- CookBook.Services Branch Coverage: 89.2%
- Overall Line Coverage: 91.6%

Code coverage was measured using Coverlet and ReportGenerator.

---

## Running the Project

### Requirements

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server

### Setup Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/DLora843/CookBook.git
   ```

2. Open `CookBook.sln` in Visual Studio.

3. Configure the SQL Server connection string in:

   `CookBook.Web/appsettings.json`

4. Set `CookBook.Web` as the startup project.

5. Open Package Manager Console and select `CookBook.Web` as the Default Project.

6. Apply database migrations:

   ```powershell
   Update-Database
   ```

7. Run the application from Visual Studio or use:

   ```bash
   dotnet run --project CookBook.Web
   ```

---

## Author

Developed as an Individual Project for the **SoftUni ASP.NET Advanced – October 2026** course.

---

## License

This project was created for educational purposes.
