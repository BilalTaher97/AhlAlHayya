using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Repositories.Implementations
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly AppDbContext _context;

        public VehicleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Driver?> GetDriverByUserIdAsync(int userId)
        {
            return await _context.Drivers
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task<List<Vehicle>> GetVehiclesByDriverIdAsync(int driverId)
        {
            return await _context.Vehicles
                .Include(v => v.VehicleType)
                .Where(v => v.DriverId == driverId)
                .OrderByDescending(v => v.VehicleId)
                .ToListAsync();
        }

        public async Task<List<VehicleType>> GetVehicleTypesAsync()
        {
            return await _context.VehicleTypes
                .OrderBy(t => t.TypeName)
                .ToListAsync();
        }

        public async Task<Vehicle> AddVehicleAsync(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

        public async Task<bool> DeleteVehicleAsync(int vehicleId, int driverId)
        {
            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v => v.VehicleId == vehicleId && v.DriverId == driverId);

            if (vehicle == null) return false;

            _context.Vehicles.Remove(vehicle);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> PlateExistsAsync(string plateNumber, int excludeVehicleId = 0)
        {
            return await _context.Vehicles
                .AnyAsync(v => v.PlateNumber == plateNumber && v.VehicleId != excludeVehicleId);
        }
    }
}
