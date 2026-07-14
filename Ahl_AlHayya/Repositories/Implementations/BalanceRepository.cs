using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ahl_AlHayya.Repositories.Implementations
{
    public class BalanceRepository : IBalanceRepository
    {
        private readonly AppDbContext _context;

        public BalanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalBalanceAsync(int userId)
        {
            // Sum all approved payments for the user (Passenger)
            var passengerPaymentsSum = await _context.Payments
                .Where(p => p.Booking.Passenger.UserId == userId && p.PaymentStatusId == 1) // status 1: assuming Approved/Completed
                .SumAsync(p => p.Amount);

            if (passengerPaymentsSum.HasValue && passengerPaymentsSum.Value > 0)
            {
                return passengerPaymentsSum.Value;
            }

            // Sum all earnings for the user (Driver)
            var driverEarningsSum = await _context.Payments
                .Where(p => p.Booking.Trip.Driver.UserId == userId && p.PaymentStatusId == 1)
                .SumAsync(p => p.Amount);

            return driverEarningsSum ?? 0;
        }

        public async Task<decimal> GetWithdrawableBalanceAsync(int userId)
        {
            // For a driver, withdrawable balance might be their total earnings minus any completed withdrawals.
            // Let's assume for this version it is 80% of total balance, or simply the same as total balance.
            // For a passenger it is 0.00 since passengers cannot withdraw.
            var isDriver = await _context.Drivers.AnyAsync(d => d.UserId == userId);
            if (!isDriver) return 0;

            var total = await GetTotalBalanceAsync(userId);
            return total * 0.9m; // 90% is withdrawable
        }
    }
}
