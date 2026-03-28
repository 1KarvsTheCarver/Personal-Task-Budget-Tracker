using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.Models;

namespace TaskTracker.Data.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly AppDbContext _context;

        public BudgetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BudgetEntry>> GetByTaskIdAsync(int taskId)
        {
            return await _context.BudgetEntries
                .Where(b => b.TaskItemId == taskId)
                .AsNoTracking()
                .OrderBy(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<BudgetEntry?> GetByIdAsync(int id)
        {
            return await _context.BudgetEntries.FindAsync(id);
        }

        public async Task<BudgetEntry> CreateAsync(BudgetEntry entry)
        {
            _context.BudgetEntries.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<BudgetEntry> UpdateAsync(BudgetEntry entry)
        {
            _context.BudgetEntries.Update(entry);
            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task DeleteAsync(int id)
        {
            var entry = await _context.BudgetEntries.FindAsync(id);
            if (entry != null)
            {
                _context.BudgetEntries.Remove(entry);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.BudgetEntries.AnyAsync(b => b.Id == id);
        }
    }
}
