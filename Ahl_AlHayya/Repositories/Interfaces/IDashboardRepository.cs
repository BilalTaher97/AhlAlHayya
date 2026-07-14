using Ahl_AlHayya.Data;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<User?> GetUserDashboardDataAsync(int userId);
        Task<int> GetDriverVehicleCountAsync(int userId);
        Task<List<Payment>> GetUserPaymentsAsync(int userId);
    }
}
