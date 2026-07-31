using Ahl_AlHayya.Models;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IRatingService
    {
        Task<RatingViewModel> GetDriverRatingsAsync(int driverId);
        Task<RatePassengerViewModel> GetRatePassengerViewModelAsync(int driverId);
        Task<bool> SavePassengerRatingAsync(int driverId, RatePassengerViewModel model);
    }
}
