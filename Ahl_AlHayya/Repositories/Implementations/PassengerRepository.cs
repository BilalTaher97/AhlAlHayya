using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ahl_AlHayya.Repositories.Implementations
{
    public class PassengerRepository : IPassengerRepository
    {
        private readonly AppDbContext _context;

        public PassengerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Passenger?> GetPassengerByUserIdAsync(int userId)
        {
            return await _context.Passengers
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Trip> CreateTripAsync(Trip trip)
        {
            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();
            return trip;
        }

        public async Task<int> GetPendingBookingStatusIdAsync()
        {
            var status = await _context.BookingStatuses
                .FirstOrDefaultAsync(s => s.StatusName == "Pending");
            return status?.BookingStatusId ?? 1;
        }

        public async Task<int> GetPendingTripStatusIdAsync()
        {
            var status = await _context.TripStatuses
                .FirstOrDefaultAsync(s => s.StatusName == "Pending");
            return status?.TripStatusId ?? 1;
        }

        public async Task<IEnumerable<Booking>> GetBookingsByPassengerIdAsync(int passengerId)
        {
            return await _context.Bookings
                .Include(b => b.Trip)
                .Include(b => b.BookingStatus)
                .Where(b => b.PassengerId == passengerId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Shipment> CreateShipmentAsync(Shipment shipment)
        {
            _context.Shipments.Add(shipment);
            await _context.SaveChangesAsync();
            return shipment;
        }

        public async Task<DepositRequest> CreateDepositRequestAsync(DepositRequest request)
        {
            _context.DepositRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<IEnumerable<DepositRequest>> GetDepositRequestsByUserIdAsync(int userId)
        {
            return await _context.DepositRequests
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }
    }
}
