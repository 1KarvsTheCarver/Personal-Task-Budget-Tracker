using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Models;

namespace TaskTracker.Data
{
    /// <summary>
    /// The EF Core DbContext — this is the gateway between your C# code and the database.
    ///
    /// How it works:
    /// - DbSet<T> properties tell EF which C# types map to database tables.
    ///   EF will create a "TaskItems" table and a "BudgetEntries" table.
    /// - OnModelCreating lets us fine-tune the mapping using the Fluent API,
    ///   which is more powerful than data annotations for complex configurations.
    /// - The base class (DbContext) provides SaveChanges, queries, change tracking, etc.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // Constructor receives DbContextOptions injected by ASP.NET Core's DI container.
        // This is how the connection string gets passed in without hardcoding it here.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // These properties are the "tables" in C# terms.
        // EF Core pluralizes the name by convention (TaskItem → TaskItems).
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<BudgetEntry> BudgetEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the TaskItem table
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.ToTable("TaskItems");
                entity.HasKey(t => t.Id);

                // Indexes speed up queries. We'll often filter/sort by DueDate and Priority.
                entity.HasIndex(t => t.DueDate);
                entity.HasIndex(t => t.Priority);
                entity.HasIndex(t => t.IsCompleted);

                // Configure the one-to-many relationship:
                // One TaskItem → many BudgetEntries
                // "WithOne" defines the inverse navigation back to TaskItem
                // "HasForeignKey" tells EF which property is the foreign key
                // "OnDelete(Cascade)" means if a TaskItem is deleted,
                //   all its BudgetEntries are deleted too (referential integrity)
                entity.HasMany(t => t.BudgetEntries)
                      .WithOne(b => b.TaskItem)
                      .HasForeignKey(b => b.TaskItemId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure the BudgetEntry table
            modelBuilder.Entity<BudgetEntry>(entity =>
            {
                entity.ToTable("BudgetEntries");
                entity.HasKey(b => b.Id);

                // Explicit decimal precision — always do this for money columns
                entity.Property(b => b.Amount)
                      .HasColumnType("decimal(18,2)");
            });
        }
    }
}
