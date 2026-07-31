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

        [HttpGet]
        [Route("profile/security")]
        public IActionResult Security()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            return View(new ChangePasswordViewModel());
        }

        [HttpGet]
        [Route("profile/files")]
        public IActionResult Files()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        [Route("profile/upload-files")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(IFormFile? idCardFront, IFormFile? driverLicense, [FromServices] IWebHostEnvironment env)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (idCardFront == null && driverLicense == null)
            {
                ModelState.AddModelError("", "الرجاء اختيار ملف واحد على الأقل.");
                return View("Files");
            }

            var uploadsFolder = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "documents");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var (_, driver) = await _profileService.UpdateDriverDocumentsAsync(userId.Value, idCardFront, driverLicense, uploadsFolder);
            
            if (driver)
            {
                TempData["SuccessMessage"] = "تم رفع الملفات بنجاح. سيتم مراجعتها من قبل الإدارة.";
            }
            else
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء حفظ الملفات.";
            }

            return RedirectToAction(nameof(Files));
        }

        [HttpPost]
        [Route("profile/change-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                return View("Security", model);
            }

            var (success, errorMessage) = await _profileService.ChangePasswordAsync(userId.Value, model.CurrentPassword, model.NewPassword);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "حدث خطأ أثناء تغيير كلمة المرور.");
                return View("Security", model);
            }

            TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح!";
            return RedirectToAction(nameof(Security));
        }
    }
}
