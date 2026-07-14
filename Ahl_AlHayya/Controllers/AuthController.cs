using Ahl_AlHayya.Models;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    /// <summary>
    /// Handles Login and Registration.
    /// Thin controller — all business logic is delegated to IAuthService.
    /// </summary>
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger      = logger;
        }

        // ─────────────────────────────────────────────────────────────────
        //  Login
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/login")]
        [Route("login")]
        [Route("~/")]
        public IActionResult Login()
        {
            // Redirect already-authenticated users to the dashboard
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [Route("auth/login")]
        [Route("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginAsync(model.Email, model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            // Store minimal user info in session
            HttpContext.Session.SetInt32("UserId",   user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? string.Empty);
            HttpContext.Session.SetString("UserEmail", user.Email ?? string.Empty);

            if (!string.IsNullOrEmpty(user.ProfileImage))
                HttpContext.Session.SetString("ProfileImage", user.ProfileImage);

            _logger.LogInformation("User {Email} logged in successfully.", model.Email);

            return RedirectToAction("Index", "Dashboard");
        }

        // ─────────────────────────────────────────────────────────────────
        //  Register
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/register")]
        [Route("register")]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [Route("auth/register")]
        [Route("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (success, errorMessage) = await _authService.RegisterAsync(model);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "حدث خطأ غير متوقع.");
                return View(model);
            }

            TempData["SuccessMessage"] = "تم إنشاء حسابك بنجاح! يمكنك الآن تسجيل الدخول.";
            return RedirectToAction(nameof(Login));
        }

        // ─────────────────────────────────────────────────────────────────
        //  Logout
        // ─────────────────────────────────────────────────────────────────

        [HttpPost]
        [Route("auth/logout")]
        [Route("logout")]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        // ─────────────────────────────────────────────────────────────────
        //  AJAX: real-time uniqueness checks
        // ─────────────────────────────────────────────────────────────────

        [HttpPost]
        [Route("auth/check-email")]
        public async Task<IActionResult> CheckEmail([FromBody] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Json(new { taken = false });

            bool taken = await _authService.IsEmailTakenAsync(email.Trim());
            return Json(new { taken });
        }

        [HttpPost]
        [Route("auth/check-phone")]
        public async Task<IActionResult> CheckPhone([FromBody] string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return Json(new { taken = false });

            bool taken = await _authService.IsPhoneTakenAsync(phone.Trim());
            return Json(new { taken });
        }
    }
}
