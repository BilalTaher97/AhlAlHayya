using Ahl_AlHayya.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IRatingRepository
    {
        Task<IEnumerable<Rating>> GetRatingsByDriverIdAsync(int driverId);
        Task<IEnumerable<Booking>> GetRecentBookingsForDriverAsync(int driverId);
        Task AddPassengerRatingAsync(Rating rating);
    }
}
