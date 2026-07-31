using Ahl_AlHayya.Data;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IBalanceRepository
    {
        Task<decimal> GetTotalBalanceAsync(int userId);
        Task<decimal> GetWithdrawableBalanceAsync(int userId);
        Task<WithdrawalRequest> SubmitWithdrawalAsync(WithdrawalRequest request);
        Task<List<WithdrawalRequest>> GetUserWithdrawalsAsync(int userId);
        Task<List<Payment>> GetUserPaymentsAsync(int userId);
        Task<DepositRequest> SubmitDepositAsync(DepositRequest request);
        Task<List<DepositRequest>> GetUserDepositsAsync(int userId);
    }
}
