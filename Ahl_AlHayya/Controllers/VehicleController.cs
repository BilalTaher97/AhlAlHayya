using Ahl_AlHayya.Models;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(IVehicleService vehicleService, ILogger<VehicleController> logger)
        {
            _vehicleService = vehicleService;
            _logger = logger;
        }

        // GET /cars
        [HttpGet]
        [Route("cars")]
        [Route("cars/index")]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _vehicleService.GetCarsPageAsync(userId.Value);
            return View(model);
        }

        // POST /cars/add
        [HttpPost]
        [Route("cars/add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddVehicleViewModel addForm)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                var pageModel = await _vehicleService.GetCarsPageAsync(userId.Value);
                pageModel.AddForm = addForm;
                TempData["ShowModal"] = true;
                return View("Index", pageModel);
            }

            var (success, errorMessage) = await _vehicleService.AddVehicleAsync(userId.Value, addForm);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "فشل إضافة السيارة.");
                var pageModel = await _vehicleService.GetCarsPageAsync(userId.Value);
                pageModel.AddForm = addForm;
                TempData["ShowModal"] = true;
                return View("Index", pageModel);
            }

            TempData["SuccessMessage"] = "تمت إضافة السيارة بنجاح!";
            return RedirectToAction(nameof(Index));
        }

        // POST /cars/delete/{id}
        [HttpPost]
        [Route("cars/delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var (success, errorMessage) = await _vehicleService.DeleteVehicleAsync(userId.Value, id);

            if (!success)
                TempData["ErrorMessage"] = errorMessage ?? "فشل حذف السيارة.";
            else
                TempData["SuccessMessage"] = "تم حذف السيارة بنجاح.";

            return RedirectToAction(nameof(Index));
        }
    }
}
