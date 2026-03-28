using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskTracker.Core.Models;

namespace TaskTracker.Web.ViewModels
{
    /// <summary>
    /// ViewModel for the Create and Edit task forms.
    ///
    /// Why a ViewModel instead of using TaskItem directly in the form?
    /// 1. TaskItem has properties (CreatedAt, UpdatedAt, BudgetEntries) that
    ///    should never come from user input — a ViewModel only exposes what the form needs.
    /// 2. We can add UI-specific helpers (like SelectList for dropdowns) that have
    ///    no place on a domain model.
    /// 3. It prevents over-posting attacks: if the form only binds this ViewModel,
    ///    a malicious user can't submit hidden fields to overwrite Id or CreatedAt.
    /// </summary>
    public class TaskFormViewModel
    {
        // Used by Edit to know which record to update. Hidden field in the form.
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Task Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }

        [Required]
        public Priority Priority { get; set; } = Priority.Medium;

        [Display(Name = "Mark as Completed")]
        public bool IsCompleted { get; set; } = false;

        // SelectList is an ASP.NET MVC type that feeds a <select> dropdown.
        // We populate it in the controller — not in the model itself, since
        // building SelectList requires the Priority enum values.
        public SelectList? PriorityOptions { get; set; }
    }
}
