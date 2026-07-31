using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Implementations
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly ILogger<VehicleService> _logger;

        public VehicleService(IVehicleRepository vehicleRepository, ILogger<VehicleService> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        public async Task<CarsViewModel> GetCarsPageAsync(int userId)
        {
            var driver = await _vehicleRepository.GetDriverByUserIdAsync(userId);
            var vehicleTypes = await _vehicleRepository.GetVehicleTypesAsync();

            var typeOptions = vehicleTypes.Select(t => new VehicleTypeOption
            {
                Id   = t.VehicleTypeId,
                Name = GetArabicTypeName(t.TypeName)
            }).ToList();

            if (driver == null)
            {
                return new CarsViewModel
                {
                    Vehicles     = new(),
                    VehicleTypes = typeOptions,
                    AddForm      = new AddVehicleViewModel()
                };
            }

            var vehicles = await _vehicleRepository.GetVehiclesByDriverIdAsync(driver.DriverId);

            var items = vehicles.Select(v => new VehicleItemViewModel
            {
                VehicleId      = v.VehicleId,
                Brand          = v.Brand ?? string.Empty,
                Model          = v.Model ?? string.Empty,
                PlateNumber    = v.PlateNumber ?? string.Empty,
                Color          = v.Color ?? "غير محدد",
                ProductionYear = v.ProductionYear ?? 0,
                TypeName       = GetArabicTypeName(v.VehicleType?.TypeName),
                TypeIcon       = GetTypeIcon(v.VehicleType?.TypeName)
            }).ToList();

            return new CarsViewModel
            {
                Vehicles     = items,
                VehicleTypes = typeOptions,
                AddForm      = new AddVehicleViewModel()
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> AddVehicleAsync(int userId, AddVehicleViewModel model)
        {
            try
            {
                var driver = await _vehicleRepository.GetDriverByUserIdAsync(userId);
                if (driver == null)
                    return (false, "لم يتم العثور على سجل السائق لحسابك.");

                if (await _vehicleRepository.PlateExistsAsync(model.PlateNumber))
                    return (false, $"رقم اللوحة '{model.PlateNumber}' مسجل بالفعل في النظام.");

                var vehicle = new Vehicle
                {
                    DriverId      = driver.DriverId,
                    VehicleTypeId = model.VehicleTypeId,
                    Brand         = model.Brand.Trim(),
                    Model         = model.Model.Trim(),
                    PlateNumber   = model.PlateNumber.Trim().ToUpper(),
                    Color         = model.Color?.Trim(),
                    ProductionYear = model.ProductionYear
                };

                await _vehicleRepository.AddVehicleAsync(vehicle);
                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding vehicle for userId {UserId}", userId);
                return (false, "حدث خطأ غير متوقع أثناء إضافة السيارة.");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteVehicleAsync(int userId, int vehicleId)
        {
            try
            {
                var driver = await _vehicleRepository.GetDriverByUserIdAsync(userId);
                if (driver == null)
                    return (false, "لم يتم العثور على سجل السائق.");

                bool deleted = await _vehicleRepository.DeleteVehicleAsync(vehicleId, driver.DriverId);
                return deleted
                    ? (true, null)
                    : (false, "لم يتم العثور على السيارة أو لا تملك صلاحية حذفها.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vehicle {VehicleId} for userId {UserId}", vehicleId, userId);
                return (false, "حدث خطأ غير متوقع أثناء حذف السيارة.");
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private static string GetArabicTypeName(string? typeName)
        {
            return typeName?.ToLower() switch
            {
                "sedan" => "سيدان",
                "suv"   => "دفع رباعي",
                "van"   => "فان",
                "bus"   => "باص",
                _       => typeName ?? "غير محدد"
            };
        }

        private static string GetTypeIcon(string? typeName)
        {
            return typeName?.ToLower() switch
            {
                "sedan" => "fas fa-car",
                "suv"   => "fas fa-truck-monster",
                "van"   => "fas fa-van-shuttle",
                "bus"   => "fas fa-bus",
                _       => "fas fa-car"
            };
        }
    }
}
