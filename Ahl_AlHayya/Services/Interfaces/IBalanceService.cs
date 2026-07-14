using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IBalanceService
    {
        Task<BalanceViewModel> GetBalanceInfoAsync(int userId);
    }
}
