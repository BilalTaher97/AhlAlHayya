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
            var passengerPaymentsSum = await _context.Payments
                .Where(p => p.Booking.Passenger.UserId == userId && p.PaymentStatusId == 1)
                .SumAsync(p => p.Amount);

            if (passengerPaymentsSum.HasValue && passengerPaymentsSum.Value > 0)
                return passengerPaymentsSum.Value;

            var driverEarningsSum = await _context.Payments
                .Where(p => p.Booking.Trip.Driver.UserId == userId && p.PaymentStatusId == 1)
                .SumAsync(p => p.Amount);

            return driverEarningsSum ?? 0;
        }

        public async Task<decimal> GetWithdrawableBalanceAsync(int userId)
        {
            var isDriver = await _context.Drivers.AnyAsync(d => d.UserId == userId);
            if (!isDriver) return 0;

            var total = await GetTotalBalanceAsync(userId);
            return total * 0.9m;
        }

        public async Task<WithdrawalRequest> SubmitWithdrawalAsync(WithdrawalRequest request)
        {
            _context.WithdrawalRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<List<WithdrawalRequest>> GetUserWithdrawalsAsync(int userId)
        {
            return await _context.WithdrawalRequests
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.CreatedAt)
                .Take(20)
                .ToListAsync();
        }

        public async Task<List<Payment>> GetUserPaymentsAsync(int userId)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Trip)
                .Where(p => p.Booking.Passenger.UserId == userId || p.Booking.Trip.Driver.UserId == userId)
                .OrderByDescending(p => p.PaymentDate)
                .Take(50)
                .ToListAsync();
        }

        public async Task<DepositRequest> SubmitDepositAsync(DepositRequest request)
        {
            _context.DepositRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<List<DepositRequest>> GetUserDepositsAsync(int userId)
        {
            return await _context.DepositRequests
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.CreatedAt)
                .Take(20)
                .ToListAsync();
        }
    }
}

