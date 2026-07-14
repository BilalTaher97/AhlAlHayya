using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    public class BalanceController : Controller
    {
        private readonly IBalanceService _balanceService;

        public BalanceController(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }

        [HttpGet]
        [Route("balance")]
        [Route("balance/index")]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _balanceService.GetBalanceInfoAsync(userId.Value);
            return View(model);
        }
    }
}
