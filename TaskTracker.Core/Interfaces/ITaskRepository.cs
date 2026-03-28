using System.Collections.Generic;
using System.Threading.Tasks;
using TaskTracker.Core.Models;

namespace TaskTracker.Core.Interfaces
{
    /// <summary>
    /// Defines the data access contract for TaskItems.
    ///
    /// By programming to this interface (not the concrete EF class), we gain:
    /// 1. Testability — tests can inject a mock that implements this interface
    /// 2. Flexibility — we can swap the EF implementation for Dapper or another ORM
    ///    without touching the Web or Core layers
    /// 3. Separation of concerns — Core doesn't know or care HOW data is stored
    ///
    /// The "Task<T>" return types are the C# async/await pattern — they allow the
    /// web server to handle other requests while waiting for the database to respond,
    /// rather than blocking a thread.
    /// </summary>
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<IEnumerable<TaskItem>> SearchAsync(string? searchTerm, Priority? priority, bool? isCompleted);
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
