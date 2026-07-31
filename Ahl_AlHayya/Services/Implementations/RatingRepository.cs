using Ahl_AlHayya.Data;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Implementations
{
    public class RatingRepository : IRatingRepository
    {
        private readonly AppDbContext _context;

        public RatingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rating>> GetRatingsByDriverIdAsync(int driverId)
        {
            // Include Passenger and then Passenger's User to get the name
            return await _context.Ratings
                .Include(r => r.Passenger)
                    .ThenInclude(p => p.User)
                .Where(r => r.DriverId == driverId && r.PassengerId != 0 && r.BookingId != 0) // Basic filter
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetRecentBookingsForDriverAsync(int driverId)
        {
            return await _context.Bookings
                .Include(b => b.Passenger)
                    .ThenInclude(p => p.User)
                .Include(b => b.Trip)
                .Where(b => b.Trip.DriverId == driverId)
                .OrderByDescending(b => b.BookingDate)
                .Take(20) // Limit to recent 20 for dropdown
                .ToListAsync();
        }

        public async Task AddPassengerRatingAsync(Rating rating)
        {
            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
        }
    }
}
