using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger)
        {
            _dashboardService = dashboardService;
            _logger           = logger;
        }

        [HttpGet]
        [Route("dashboard")]
        [Route("dashboard/index")]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                // Force login if no session exists
                return RedirectToAction("Login", "Auth");
            }

            var model = await _dashboardService.GetDashboardDataAsync(userId.Value);
            if (model == null)
            {
                _logger.LogWarning("User with ID {UserId} was not found but session existed. Clearing session.", userId.Value);
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            return View(model);
        }
    }
}
