using Ahl_AlHayya.Models;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Implementations
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly ILogger<RatingService> _logger;

        public RatingService(IRatingRepository ratingRepository, ILogger<RatingService> logger)
        {
            _ratingRepository = ratingRepository;
            _logger = logger;
        }

        public async Task<RatingViewModel> GetDriverRatingsAsync(int driverId)
        {
            try
            {
                var ratings = await _ratingRepository.GetRatingsByDriverIdAsync(driverId);
                var ratingList = ratings.ToList();

                var viewModel = new RatingViewModel
                {
                    TotalRatings = ratingList.Count,
                    AverageRating = ratingList.Any() ? ratingList.Average(r => r.Stars ?? 0) : 0,
                    Reviews = ratingList.Select(r => new ReviewItemViewModel
                    {
                        PassengerName = r.Passenger?.User?.FullName ?? "مستخدم غير معروف",
                        Stars = r.Stars ?? 0,
                        Comment = r.Comment ?? "",
                        TimeAgo = GetTimeAgo(r.CreatedAt)
                    }).ToList()
                };

                return viewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving driver ratings for driver ID {DriverId}", driverId);
                return new RatingViewModel(); // Return empty model on error
            }
        }

        public async Task<RatePassengerViewModel> GetRatePassengerViewModelAsync(int driverId)
        {
            var viewModel = new RatePassengerViewModel();
            try
            {
                var recentBookings = await _ratingRepository.GetRecentBookingsForDriverAsync(driverId);
                
                viewModel.RecentPassengers = recentBookings.Select(b => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = b.BookingId.ToString(),
                    Text = $"{b.Passenger?.User?.FullName ?? "مجهول"} (رحلة {b.Trip?.PickupLocation} - {b.Trip?.Destination})"
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recent bookings for driver ID {DriverId}", driverId);
            }
            return viewModel;
        }

        public async Task<bool> SavePassengerRatingAsync(int driverId, RatePassengerViewModel model)
        {
            try
            {
                var bookings = await _ratingRepository.GetRecentBookingsForDriverAsync(driverId);
                var booking = bookings.FirstOrDefault(b => b.BookingId == model.SelectedBookingId);
                
                if (booking == null) return false;

                var rating = new Data.Rating
                {
                    BookingId = booking.BookingId,
                    PassengerId = booking.PassengerId,
                    DriverId = driverId,
                    Stars = model.Stars,
                    Comment = model.Comment,
                    CreatedAt = DateTime.Now
                };

                await _ratingRepository.AddPassengerRatingAsync(rating);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving rating for passenger by driver ID {DriverId}", driverId);
                return false;
            }
        }

        private string GetTimeAgo(DateTime? date)
        {
            if (!date.HasValue) return "";

            var timeSpan = DateTime.Now - date.Value;
            
            if (timeSpan.TotalMinutes < 60)
                return $"منذ {Math.Max(1, (int)timeSpan.TotalMinutes)} دقيقة";
            if (timeSpan.TotalHours < 24)
                return $"منذ {(int)timeSpan.TotalHours} ساعة";
            if (timeSpan.TotalDays < 30)
                return $"منذ {(int)timeSpan.TotalDays} يوم";
            if (timeSpan.TotalDays < 365)
                return $"منذ {(int)(timeSpan.TotalDays / 30)} شهر";
            
            return $"منذ {(int)(timeSpan.TotalDays / 365)} سنة";
        }
    }
}
