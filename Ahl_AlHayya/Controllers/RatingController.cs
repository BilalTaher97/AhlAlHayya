using Ahl_AlHayya.Services.Interfaces;
using Ahl_AlHayya.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Controllers
{
    // [Authorize] - Uncomment when auth is fully setup
    public class RatingController : Controller
    {
        private readonly IRatingService _ratingService;
        private readonly ILogger<RatingController> _logger;

        public RatingController(IRatingService ratingService, ILogger<RatingController> logger)
        {
            _ratingService = ratingService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // For now, hardcode DriverId to 1 for testing, but try to get from claims if possible
            int driverId = 1;
            
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int parsedUserId))
            {
                // Ideally, we'd lookup DriverId by UserId here.
                // driverId = await _driverService.GetDriverIdByUserIdAsync(parsedUserId);
                // We'll stick to 1 for testing to ensure data loads if available
            }

            var viewModel = await _ratingService.GetDriverRatingsAsync(driverId);
            return View(viewModel);
        }

        public async Task<IActionResult> RatePassenger()
        {
            int driverId = 1; // Dummy driver ID for testing

            var viewModel = await _ratingService.GetRatePassengerViewModelAsync(driverId);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RatePassenger(RatePassengerViewModel model)
        {
            int driverId = 1; // Dummy driver ID for testing

            if (!ModelState.IsValid || model.Stars == 0)
            {
                // Re-populate recent passengers dropdown if form validation fails
                var freshModel = await _ratingService.GetRatePassengerViewModelAsync(driverId);
                model.RecentPassengers = freshModel.RecentPassengers;
                return View(model);
            }

            var success = await _ratingService.SavePassengerRatingAsync(driverId, model);
            
            if (success)
            {
                // In a real app we might redirect to a success page or use TempData
                return RedirectToAction(nameof(RatePassenger)); 
            }

            ModelState.AddModelError("", "حدث خطأ أثناء حفظ التقييم. حاول مرة أخرى.");
            var failedModel = await _ratingService.GetRatePassengerViewModelAsync(driverId);
            model.RecentPassengers = failedModel.RecentPassengers;
            return View(model);
        }
    }
}
