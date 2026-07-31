using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Repositories.Implementations
{
    public class FineRepository : IFineRepository
    {
        private readonly AppDbContext _context;

        public FineRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Fine>> GetUserFinesAsync(int userId)
        {
            return await _context.Fines
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalUnpaidFinesAsync(int userId)
        {
            return await _context.Fines
                .Where(f => f.UserId == userId && f.IsPaid == false)
                .SumAsync(f => (decimal?)f.Amount) ?? 0m;
        }
    }
}
