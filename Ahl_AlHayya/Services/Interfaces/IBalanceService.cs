using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IBalanceService
    {
        Task<BalanceViewModel> GetBalanceInfoAsync(int userId);
        Task<WithdrawViewModel> GetWithdrawPageAsync(int userId);
        Task<(bool Success, string Message)> SubmitWithdrawalAsync(int userId, WithdrawViewModel model);
        Task<TransactionsViewModel> GetTransactionsAsync(int userId);
        Task<(bool Success, string Message)> SubmitCliqDepositAsync(int userId, DepositCliqViewModel model, string? imagePath);
    }
}
