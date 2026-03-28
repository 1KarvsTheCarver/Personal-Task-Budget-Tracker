using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Models;

namespace TaskTracker.Web.Controllers
{
    /// <summary>
    /// Handles budget entry CRUD. Budget entries are always scoped to a parent task,
    /// so every action receives a taskId and redirects back to Tasks/Details when done.
    /// </summary>
    public class BudgetEntriesController : Controller
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly ITaskRepository   _taskRepository;

        public BudgetEntriesController(
            IBudgetRepository budgetRepository,
            ITaskRepository taskRepository)
        {
            _budgetRepository = budgetRepository;
            _taskRepository   = taskRepository;
        }

        // GET /BudgetEntries/Create?taskId=5
        public async Task<IActionResult> Create(int taskId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null) return NotFound();

            // Pass the parent task name to the view so the form shows context
            ViewBag.TaskTitle = task.Title;
            ViewBag.TaskId    = taskId;

            return View(new BudgetEntry { TaskItemId = taskId });
        }

        // POST /BudgetEntries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BudgetEntry entry)
        {
            // Remove the navigation property from ModelState — EF populates it,
            // the form doesn't submit it, so ModelState considers it invalid without this.
            ModelState.Remove(nameof(BudgetEntry.TaskItem));

            if (!ModelState.IsValid)
            {
                var task = await _taskRepository.GetByIdAsync(entry.TaskItemId);
                ViewBag.TaskTitle = task?.Title;
                ViewBag.TaskId    = entry.TaskItemId;
                return View(entry);
            }

            entry.CreatedAt = DateTime.UtcNow;
            await _budgetRepository.CreateAsync(entry);

            TempData["SuccessMessage"] = $"Budget entry \"{entry.Description}\" added.";
            return RedirectToAction("Details", "Tasks", new { id = entry.TaskItemId });
        }

        // GET /BudgetEntries/Edit/3
        public async Task<IActionResult> Edit(int id)
        {
            var entry = await _budgetRepository.GetByIdAsync(id);
            if (entry == null) return NotFound();

            var task = await _taskRepository.GetByIdAsync(entry.TaskItemId);
            ViewBag.TaskTitle = task?.Title;
            ViewBag.TaskId    = entry.TaskItemId;

            return View(entry);
        }

        // POST /BudgetEntries/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BudgetEntry entry)
        {
            if (id != entry.Id) return BadRequest();

            ModelState.Remove(nameof(BudgetEntry.TaskItem));

            if (!ModelState.IsValid)
            {
                var task = await _taskRepository.GetByIdAsync(entry.TaskItemId);
                ViewBag.TaskTitle = task?.Title;
                ViewBag.TaskId    = entry.TaskItemId;
                return View(entry);
            }

            await _budgetRepository.UpdateAsync(entry);
            TempData["SuccessMessage"] = $"Budget entry \"{entry.Description}\" updated.";
            return RedirectToAction("Details", "Tasks", new { id = entry.TaskItemId });
        }

        // POST /BudgetEntries/Delete/3?taskId=5
        // Delete has no confirmation page — it's a minor child record.
        // The taskId is needed so we know where to redirect after deletion.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int taskId)
        {
            if (!await _budgetRepository.ExistsAsync(id))
                return NotFound();

            await _budgetRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Budget entry removed.";
            return RedirectToAction("Details", "Tasks", new { id = taskId });
        }
    }
}
