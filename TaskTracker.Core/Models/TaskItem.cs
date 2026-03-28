using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Core.Models
{
    /// <summary>
    /// Represents a single task in the tracker.
    /// This is a POCO (Plain Old C# Object) — no framework dependencies,
    /// making it easy to test and reuse across layers.
    /// </summary>
    public class TaskItem
    {
        // Primary key — EF Core sees the "Id" convention and maps this to
        // an auto-incrementing INT IDENTITY column in SQL Server automatically.
        public int Id { get; set; }

        // [Required] tells EF Core: NOT NULL in the DB.
        // It also tells ASP.NET MVC's model binding to reject empty submissions.
        // [StringLength] maps to NVARCHAR(200) and adds a max-length validation rule.
        [Required]
        [StringLength(200)]
        [Display(Name = "Task Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        // [DataType] is a hint to the MVC view engine — it renders an <input type="date">
        // instead of a plain text box when you use Html helpers or Tag Helpers.
        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }

        // Enum stored as an int column in the DB. The [Required] ensures
        // it is always set — no NULL priorities allowed.
        [Required]
        public Priority Priority { get; set; } = Priority.Medium;

        // Tracks whether the task is complete. Defaults to false (open).
        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation property — one task can have many budget entries.
        // EF Core uses this to generate the foreign key relationship.
        // "virtual" enables lazy loading if we configure it later.
        public virtual ICollection<BudgetEntry> BudgetEntries { get; set; } = new List<BudgetEntry>();

        // Computed property (not stored in DB — [NotMapped] tells EF to skip it).
        // Sums all budget entries associated with this task.
        [NotMapped]
        public decimal TotalBudget => BudgetEntries?.Sum(b => b.Amount) ?? 0;
    }

    /// <summary>
    /// Represents the urgency/importance level of a task.
    /// Stored as an integer (0, 1, 2) in the database.
    /// </summary>
    public enum Priority
    {
        Low = 0,
        Medium = 1,
        High = 2
    }
}
