# Personal Task & Budget Tracker

A full-stack ASP.NET Core MVC web application for managing tasks and their associated costs. Built to demonstrate enterprise .NET development patterns including N-tier architecture, Entity Framework Core, stored procedures, AJAX, and unit testing.

## Features

- **Task management** — create, view, edit, and delete tasks with title, description, due date, and priority
- **Budget tracking** — attach multiple budget line items (labor, materials, software, travel) to each task
- **Live search** — AJAX-powered search and filter by title, priority, and status — no page reload
- **Overdue detection** — tasks past their due date are highlighted automatically
- **Summary dashboard** — at-a-glance counts for total, open, completed, and high-priority tasks

## Tech Stack

| Layer | Technology |
|---|---|
| Presentation | ASP.NET Core MVC, Razor Views, Bootstrap 5, jQuery |
| Business Logic | C# Service classes (N-tier) |
| Data Access | Entity Framework Core 9, Repository pattern |
| Database | SQL Server (LocalDB for development) |
| Query Optimization | SQL Server Stored Procedures |
| Testing | xUnit, Moq |
| Language | C# / .NET 10 |

## Project Structure

```
TaskTracker/
├── TaskTracker.Core/        # Domain models, interfaces, business logic services
│   ├── Models/              # TaskItem, BudgetEntry, enums
│   ├── Interfaces/          # ITaskRepository, IBudgetRepository, ITaskService
│   └── Services/            # TaskService (business rules)
├── TaskTracker.Data/        # Entity Framework, repositories, migrations
│   ├── AppDbContext.cs
│   ├── Migrations/
│   └── Repositories/        # TaskRepository, BudgetRepository
├── TaskTracker.Web/         # ASP.NET Core MVC — controllers, views, DI config
│   ├── Controllers/         # TasksController, BudgetEntriesController
│   ├── Views/               # Razor views per controller
│   └── ViewModels/          # Form-specific view models
└── TaskTracker.Tests/       # xUnit unit tests with Moq
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express or SQL Server LocalDB
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### Setup

```bash
# Clone the repo
git clone https://github.com/1KarvsTheCarver/Personal-Task-Budget-Tracker.git
cd Personal-Task-Budget-Tracker

# Apply database migrations (creates the database and tables)
dotnet ef database update --project TaskTracker.Data --startup-project TaskTracker.Web

# Run the app
dotnet run --project TaskTracker.Web
```

Then open `http://localhost:5244/Tasks` in your browser.

> The default connection string targets `(localdb)\MSSQLLocalDB`. To use SQL Server Express, update `"DefaultConnection"` in `TaskTracker.Web/appsettings.json`.

### Run Tests

```bash
dotnet test TaskTracker.Tests
```

## Key Patterns Demonstrated

- **N-Tier Architecture** — Core (domain), Data (EF), Web (MVC), Tests are separate projects with controlled dependencies
- **Dependency Injection** — controllers and services receive interfaces via constructor injection; implementations are registered in `Program.cs`
- **Repository Pattern** — data access is abstracted behind `ITaskRepository` / `IBudgetRepository`; EF Core details never leak into the Web layer
- **Stored Procedure** — `usp_SearchTasks` handles filtered search with nullable parameter pattern; called via `FromSqlRaw` with `SqlParameter` to prevent SQL injection
- **Post/Redirect/Get** — all write actions redirect after saving to prevent duplicate form submissions on browser refresh
- **CSRF Protection** — `[ValidateAntiForgeryToken]` on every POST action
- **Unit Testing with Mocks** — `TaskService` is tested in isolation using Moq to fake the repository; no database required to run tests

## Screenshots

| Task List | Task Details |
|---|---|
| ![Task list with search and filter](.github/screenshots/task-list.png) | ![Task details with budget entries](.github/screenshots/task-details.png) |
