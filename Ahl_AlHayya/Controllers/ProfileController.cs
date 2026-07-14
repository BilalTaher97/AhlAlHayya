using Ahl_AlHayya.Models;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(IProfileService profileService, ILogger<ProfileController> logger)
        {
            _profileService = profileService;
            _logger = logger;
        }

        [HttpGet]
        [Route("profile")]
        [Route("profile/index")]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _profileService.GetProfileAsync(userId.Value);
            if (model == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            return View(model);
        }

        [HttpPost]
        [Route("profile/update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProfileViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var (success, errorMessage) = await _profileService.UpdateProfileAsync(userId.Value, model);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "خطأ أثناء تحديث الملف الشخصي.");
                return View("Index", model);
            }

            // Update session values with new profile details
            HttpContext.Session.SetString("UserName", model.FullName);
            HttpContext.Session.SetString("UserEmail", model.Email);

            TempData["SuccessMessage"] = "تم حفظ التغييرات بنجاح!";
            return RedirectToAction(nameof(Index));
        }
    }
}
