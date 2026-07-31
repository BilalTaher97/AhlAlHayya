using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Controllers
{
    public class FineController : Controller
    {
        private readonly IFineService _fineService;

        public FineController(IFineService fineService)
        {
            _fineService = fineService;
        }

        [HttpGet]
        [Route("fines")]
        [Route("fines/index")]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _fineService.GetUserFinesPageAsync(userId.Value);
            return View(model);
        }
    }
}
