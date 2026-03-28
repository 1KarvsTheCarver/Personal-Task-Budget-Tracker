using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Core.Models
{
    /// <summary>
    /// Represents a single budget line item associated with a task.
    /// A task can have multiple budget entries (e.g., labor, materials, licensing).
    /// This models a one-to-many relationship: one TaskItem → many BudgetEntries.
    /// </summary>
    public class BudgetEntry
    {
        public int Id { get; set; }

        // Foreign key — this column in the DB will hold the Id of the parent TaskItem.
        // EF Core detects the "TaskItemId" naming convention and links it to TaskItem.Id.
        [Required]
        public int TaskItemId { get; set; }

        [Required]
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        // [Column(TypeName)] explicitly tells EF Core to use DECIMAL(18,2) in SQL Server.
        // Without this, EF might use FLOAT which loses precision for currency values.
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999.99, ErrorMessage = "Amount must be between 0 and 999,999.99")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        // Tracks what category of expense this is (labor, materials, etc.)
        [Required]
        [Display(Name = "Category")]
        public BudgetCategory Category { get; set; } = BudgetCategory.Other;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property back to the parent task.
        // "virtual" supports lazy loading. The "?" makes it nullable to avoid
        // non-nullable reference type warnings — EF will populate it when needed.
        public virtual TaskItem? TaskItem { get; set; }
    }

    /// <summary>
    /// Categories for budget entries to allow grouping and filtering.
    /// </summary>
    public enum BudgetCategory
    {
        Labor = 0,
        Materials = 1,
        Software = 2,
        Travel = 3,
        Other = 4
    }
}
