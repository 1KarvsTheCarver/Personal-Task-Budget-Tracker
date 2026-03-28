using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Services;
using TaskTracker.Data;
using TaskTracker.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── Add services to the DI container ──────────────────────────────────────────
// MVC with Razor views (controllers + .cshtml views)
builder.Services.AddControllersWithViews();

// Register AppDbContext with EF Core + SQL Server.
// The connection string comes from appsettings.json — never hardcode it here.
// AddDbContext registers DbContext as "scoped" (one instance per HTTP request),
// which is the correct lifetime for a DbContext.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register our repository.
// AddScoped means one instance per HTTP request — same lifetime as AppDbContext.
// When a TasksController is created, ASP.NET Core sees it needs ITaskRepository,
// finds this registration, and injects a TaskRepository automatically.
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// ── Build the app and configure the HTTP pipeline ─────────────────────────────
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

// Default route: /Tasks → TasksController.Index
// We change the default controller from Home to Tasks so the app lands on tasks
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tasks}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
