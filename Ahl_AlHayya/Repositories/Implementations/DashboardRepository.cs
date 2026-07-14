using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ahl_AlHayya.Repositories.Implementations
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserDashboardDataAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Driver)
                .Include(u => u.Passenger)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<int> GetDriverVehicleCountAsync(int userId)
        {
            var driver = await _context.Drivers
                .Include(d => d.Vehicles)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            return driver?.Vehicles.Count ?? 0;
        }

        public async Task<List<Payment>> GetUserPaymentsAsync(int userId)
        {
            // A user can have payments either as a passenger booking or driver trips.
            // Let's get passenger bookings' payments first.
            var passengerPayments = await _context.Payments
                .Include(p => p.PaymentMethod)
                .Include(p => p.PaymentStatus)
                .Where(p => p.Booking.Passenger.UserId == userId)
                .OrderByDescending(p => p.PaymentDate)
                .Take(5)
                .ToListAsync();

            if (passengerPayments.Any())
            {
                return passengerPayments;
            }

            // Otherwise check if driver trips bookings have payments
            var driverPayments = await _context.Payments
                .Include(p => p.PaymentMethod)
                .Include(p => p.PaymentStatus)
                .Where(p => p.Booking.Trip.Driver.UserId == userId)
                .OrderByDescending(p => p.PaymentDate)
                .Take(5)
                .ToListAsync();

            return driverPayments;
        }
    }
}
