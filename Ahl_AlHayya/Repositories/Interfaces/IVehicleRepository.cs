using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IVehicleRepository
    {
        Task<Driver?> GetDriverByUserIdAsync(int userId);
        Task<List<Vehicle>> GetVehiclesByDriverIdAsync(int driverId);
        Task<List<VehicleType>> GetVehicleTypesAsync();
        Task<Vehicle> AddVehicleAsync(Vehicle vehicle);
        Task<bool> DeleteVehicleAsync(int vehicleId, int driverId);
        Task<bool> PlateExistsAsync(string plateNumber, int excludeVehicleId = 0);
    }
}
