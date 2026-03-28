using System.Collections.Generic;
using System.Threading.Tasks;
using TaskTracker.Core.Models;

namespace TaskTracker.Core.Interfaces
{
    public interface IBudgetRepository
    {
        Task<IEnumerable<BudgetEntry>> GetByTaskIdAsync(int taskId);
        Task<BudgetEntry?> GetByIdAsync(int id);
        Task<BudgetEntry> CreateAsync(BudgetEntry entry);
        Task<BudgetEntry> UpdateAsync(BudgetEntry entry);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
