using Ahl_AlHayya.Models;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IVehicleService
    {
        Task<CarsViewModel> GetCarsPageAsync(int userId);
        Task<(bool Success, string? ErrorMessage)> AddVehicleAsync(int userId, AddVehicleViewModel model);
        Task<(bool Success, string? ErrorMessage)> DeleteVehicleAsync(int userId, int vehicleId);
    }
}
