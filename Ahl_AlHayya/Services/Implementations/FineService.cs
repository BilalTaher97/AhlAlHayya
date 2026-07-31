using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Implementations
{
    public class FineService : IFineService
    {
        private readonly IFineRepository _fineRepository;

        public FineService(IFineRepository fineRepository)
        {
            _fineRepository = fineRepository;
        }

        public async Task<FinesViewModel> GetUserFinesPageAsync(int userId)
        {
            var fines = await _fineRepository.GetUserFinesAsync(userId);
            var unpaidTotal = await _fineRepository.GetTotalUnpaidFinesAsync(userId);

            var unpaidItems = fines
                .Where(f => !f.IsPaid)
                .Select(f => new FineItemViewModel
                {
                    FineId = f.FineId,
                    Amount = f.Amount,
                    Reason = f.Reason,
                    IsPaid = f.IsPaid,
                    CreatedAt = f.CreatedAt,
                    DateText = f.CreatedAt.ToString("yyyy/MM/dd")
                }).ToList();

            var paidItems = fines
                .Where(f => f.IsPaid)
                .Select(f => new FineItemViewModel
                {
                    FineId = f.FineId,
                    Amount = f.Amount,
                    Reason = f.Reason,
                    IsPaid = f.IsPaid,
                    CreatedAt = f.CreatedAt,
                    DateText = f.CreatedAt.ToString("yyyy/MM/dd")
                }).ToList();

            return new FinesViewModel
            {
                UnpaidFines = unpaidItems,
                PaidFines = paidItems,
                TotalUnpaidAmount = unpaidTotal
            };
        }
    }
}
