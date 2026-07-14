using Ahl_AlHayya.Data;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IBalanceRepository
    {
        Task<decimal> GetTotalBalanceAsync(int userId);
        Task<decimal> GetWithdrawableBalanceAsync(int userId);
    }
}
