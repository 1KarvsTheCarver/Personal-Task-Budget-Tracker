using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Models;

namespace TaskTracker.Core.Services
{
    /// <summary>
    /// Implements business rules for task operations.
    ///
    /// The service depends on ITaskRepository (an abstraction), never on EF directly.
    /// This means unit tests can inject a fake repository and test the rules here
    /// without ever touching a real database.
    ///
    /// Return pattern: (bool Success, string? Error, T? Result)
    /// Instead of throwing exceptions for expected failures (like "title is blank"),
    /// we return a result tuple. The controller reads Success/Error and acts accordingly.
    /// This keeps the happy path clean and makes tests easy to assert on.
    /// </summary>
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
            => await _taskRepository.GetAllAsync();

        public async Task<IEnumerable<TaskItem>> SearchTasksAsync(
            string? searchTerm, Priority? priority, bool? isCompleted)
            => await _taskRepository.SearchAsync(searchTerm, priority, isCompleted);

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
            => await _taskRepository.GetByIdAsync(id);

        public async Task<(bool Success, string? Error, TaskItem? Task)> CreateTaskAsync(TaskItem task)
        {
            // ── Business rules ───────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(task.Title))
                return (false, "Title is required.", null);

            if (task.Title.Length > 200)
                return (false, "Title cannot exceed 200 characters.", null);

            // Due dates in the past are allowed (backfilling old work) but we
            // set CreatedAt server-side so the client can't fake it.
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = null;

            var created = await _taskRepository.CreateAsync(task);
            return (true, null, created);
        }

        public async Task<(bool Success, string? Error, TaskItem? Task)> UpdateTaskAsync(TaskItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
                return (false, "Title is required.", null);

            if (task.Title.Length > 200)
                return (false, "Title cannot exceed 200 characters.", null);

            if (!await _taskRepository.ExistsAsync(task.Id))
                return (false, "Task not found.", null);

            task.UpdatedAt = DateTime.UtcNow;
            var updated = await _taskRepository.UpdateAsync(task);
            return (true, null, updated);
        }

        public async Task<(bool Success, string? Error)> DeleteTaskAsync(int id)
        {
            if (!await _taskRepository.ExistsAsync(id))
                return (false, "Task not found.");

            await _taskRepository.DeleteAsync(id);
            return (true, null);
        }
    }
}
