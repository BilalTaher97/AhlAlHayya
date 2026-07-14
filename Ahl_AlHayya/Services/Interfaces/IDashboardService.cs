using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel?> GetDashboardDataAsync(int userId);
    }
}
