using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Models;

namespace TaskTracker.Data.Repositories
{
    /// <summary>
    /// Concrete EF Core implementation of ITaskRepository.
    ///
    /// This class lives in the Data layer because it has a direct dependency
    /// on AppDbContext (EF). The Core and Web layers never see this class directly —
    /// they only see the ITaskRepository interface.
    ///
    /// Key EF patterns used here:
    /// - .Include() = SQL JOIN — loads related BudgetEntries in the same query
    /// - .AsNoTracking() = tells EF not to watch the entity for changes (faster for reads)
    /// - await/async = non-blocking DB calls
    /// </summary>
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        // Constructor injection — ASP.NET Core's DI container will supply AppDbContext
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            // .Include(t => t.BudgetEntries) generates a JOIN so each TaskItem
            // comes back with its budget entries already populated.
            // .AsNoTracking() skips EF's change-tracking overhead since we're
            // just reading for display purposes.
            return await _context.TaskItems
                .Include(t => t.BudgetEntries)
                .AsNoTracking()
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.TaskItems
                .Include(t => t.BudgetEntries)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();  // Writes the INSERT to the DB
            return task;  // EF has populated task.Id with the generated identity value
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task)
        {
            task.UpdatedAt = System.DateTime.UtcNow;
            _context.TaskItems.Update(task);
            await _context.SaveChangesAsync();  // Writes the UPDATE to the DB
            return task;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _context.TaskItems.FindAsync(id);
            if (task != null)
            {
                _context.TaskItems.Remove(task);
                await _context.SaveChangesAsync();  // Writes the DELETE to the DB
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.TaskItems.AnyAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> SearchAsync(
            string? searchTerm, Priority? priority, bool? isCompleted)
        {
            // Calls the stored procedure usp_SearchTasks created in the
            // AddSearchTasksProcedure migration. SqlParameter prevents SQL injection.
            var searchParam   = new Microsoft.Data.SqlClient.SqlParameter("@SearchTerm",
                                    (object?)searchTerm ?? System.DBNull.Value);
            var priorityParam = new Microsoft.Data.SqlClient.SqlParameter("@Priority",
                                    priority.HasValue ? (object)(int)priority.Value : System.DBNull.Value);
            var completedParam = new Microsoft.Data.SqlClient.SqlParameter("@IsCompleted",
                                    isCompleted.HasValue ? (object)isCompleted.Value : System.DBNull.Value);

            // FromSqlRaw executes the stored procedure and maps the result rows
            // back to TaskItem objects. EF still does the object mapping.
            return await _context.TaskItems
                .FromSqlRaw("EXEC usp_SearchTasks @SearchTerm, @Priority, @IsCompleted",
                    searchParam, priorityParam, completedParam)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
