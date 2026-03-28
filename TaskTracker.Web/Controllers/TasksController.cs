using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Models;
using TaskTracker.Web.ViewModels;

namespace TaskTracker.Web.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;

        // Now depends on ITaskService (business layer), not ITaskRepository directly.
        // The service handles rules; the repository handles storage.
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET /Tasks
        public async Task<IActionResult> Index()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return View(tasks);
        }

        // GET /Tasks/Search?searchTerm=fix&priority=2&isCompleted=false
        // This is the AJAX endpoint — returns JSON, not a View.
        // jQuery calls this as the user types in the search box.
        [HttpGet]
        public async Task<IActionResult> Search(string? searchTerm, int? priority, bool? isCompleted)
        {
            Priority? priorityEnum = priority.HasValue ? (Priority)priority.Value : null;

            var tasks = await _taskService.SearchTasksAsync(searchTerm, priorityEnum, isCompleted);

            // Project to an anonymous object — only send the fields the UI needs.
            // Never return full domain objects to the client; they may contain
            // more data than the front-end should see.
            var result = tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                dueDate        = t.DueDate?.ToString("MMM d, yyyy"),
                isOverdue      = !t.IsCompleted && t.DueDate.HasValue && t.DueDate.Value.Date < DateTime.Today,
                priority       = t.Priority.ToString(),
                priorityLevel  = (int)t.Priority,
                t.IsCompleted,
                totalBudget    = t.TotalBudget.ToString("C"),
                budgetCount    = t.BudgetEntries?.Count ?? 0
            });

            return Json(result);
        }

        // GET /Tasks/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        // GET /Tasks/Create
        public IActionResult Create()
        {
            var viewModel = new TaskFormViewModel
            {
                DueDate = DateTime.Today.AddDays(7),
                PriorityOptions = BuildPrioritySelectList(Priority.Medium)
            };
            return View(viewModel);
        }

        // POST /Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.PriorityOptions = BuildPrioritySelectList(viewModel.Priority);
                return View(viewModel);
            }

            var task = new TaskItem
            {
                Title       = viewModel.Title,
                Description = viewModel.Description,
                DueDate     = viewModel.DueDate,
                Priority    = viewModel.Priority,
                IsCompleted = viewModel.IsCompleted
            };

            var (success, error, _) = await _taskService.CreateTaskAsync(task);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                viewModel.PriorityOptions = BuildPrioritySelectList(viewModel.Priority);
                return View(viewModel);
            }

            TempData["SuccessMessage"] = $"Task \"{task.Title}\" created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Tasks/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null) return NotFound();

            var viewModel = new TaskFormViewModel
            {
                Id          = task.Id,
                Title       = task.Title,
                Description = task.Description,
                DueDate     = task.DueDate,
                Priority    = task.Priority,
                IsCompleted = task.IsCompleted,
                PriorityOptions = BuildPrioritySelectList(task.Priority)
            };
            return View(viewModel);
        }

        // POST /Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskFormViewModel viewModel)
        {
            if (id != viewModel.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                viewModel.PriorityOptions = BuildPrioritySelectList(viewModel.Priority);
                return View(viewModel);
            }

            var task = new TaskItem
            {
                Id          = viewModel.Id,
                Title       = viewModel.Title,
                Description = viewModel.Description,
                DueDate     = viewModel.DueDate,
                Priority    = viewModel.Priority,
                IsCompleted = viewModel.IsCompleted
            };

            var (success, error, _) = await _taskService.UpdateTaskAsync(task);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                viewModel.PriorityOptions = BuildPrioritySelectList(viewModel.Priority);
                return View(viewModel);
            }

            TempData["SuccessMessage"] = $"Task \"{task.Title}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Tasks/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        // POST /Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null) return NotFound();

            var (success, error) = await _taskService.DeleteTaskAsync(id);
            if (!success)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = $"Task \"{task.Title}\" deleted.";
            return RedirectToAction(nameof(Index));
        }

        private static SelectList BuildPrioritySelectList(Priority selectedValue)
        {
            var items = new[]
            {
                new { Value = (int)Priority.Low,    Text = "Low" },
                new { Value = (int)Priority.Medium, Text = "Medium" },
                new { Value = (int)Priority.High,   Text = "High" }
            };
            return new SelectList(items, "Value", "Text", (int)selectedValue);
        }
    }
}
