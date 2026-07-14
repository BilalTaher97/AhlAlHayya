using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;

namespace Ahl_AlHayya.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardViewModel?> GetDashboardDataAsync(int userId)
        {
            var user = await _dashboardRepository.GetUserDashboardDataAsync(userId);
            if (user == null) return null;

            var vehicleCount = await _dashboardRepository.GetDriverVehicleCountAsync(userId);
            var payments = await _dashboardRepository.GetUserPaymentsAsync(userId);

            // Compute files count: profile image (+1), and if they registered as a driver they have ID uploads.
            // Let's count 1 if profile image exists, and if driver exists we assume 2 ID files were uploaded.
            int uploadedFiles = 0;
            if (!string.IsNullOrEmpty(user.ProfileImage))
                uploadedFiles++;
            
            if (user.Driver != null)
            {
                // Assuming front/back IDs were uploaded during driver registration
                uploadedFiles += 2; 
            }

            var model = new DashboardViewModel
            {
                UserId             = user.UserId,
                FullName           = user.FullName,
                Email              = user.Email ?? string.Empty,
                PhoneNumber        = user.PhoneNumber,
                IsActive           = user.IsActive,
                ProfileImage       = user.ProfileImage,
                VehicleCount       = vehicleCount,
                UploadedFilesCount = uploadedFiles,
                RecentPayments     = payments.Select(p => new DashboardPaymentDto
                {
                    Amount        = p.Amount ?? 0,
                    PaymentMethod = p.PaymentMethod?.MethodName ?? "نقدي",
                    PaymentStatus = p.PaymentStatus?.StatusName ?? "معلق",
                    PaymentDate   = p.PaymentDate
                }).ToList()
            };

            return model;
        }
    }
}
