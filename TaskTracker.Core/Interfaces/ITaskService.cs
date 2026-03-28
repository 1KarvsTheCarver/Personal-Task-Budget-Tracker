using System.Collections.Generic;
using System.Threading.Tasks;
using TaskTracker.Core.Models;

namespace TaskTracker.Core.Interfaces
{
    /// <summary>
    /// Business logic contract for task operations.
    /// The service layer sits between the controller and repository.
    /// It owns rules like validation, defaulting, and orchestration
    /// that don't belong in the controller (UI concern) or repository (data concern).
    /// </summary>
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();
        Task<IEnumerable<TaskItem>> SearchTasksAsync(string? searchTerm, Priority? priority, bool? isCompleted);
        Task<TaskItem?> GetTaskByIdAsync(int id);
        Task<(bool Success, string? Error, TaskItem? Task)> CreateTaskAsync(TaskItem task);
        Task<(bool Success, string? Error, TaskItem? Task)> UpdateTaskAsync(TaskItem task);
        Task<(bool Success, string? Error)> DeleteTaskAsync(int id);
    }
}
