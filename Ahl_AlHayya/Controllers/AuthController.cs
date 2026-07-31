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
        //  User (Passenger) Login — Main entry point (root URL)
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/login")]
        [Route("login")]
        [Route("~/")]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View("UserLogin");   // root URL → User (Passenger) login page
        }

        [HttpPost]
        [Route("auth/login")]
        [Route("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("UserLogin", model);

            // Try to log in as a User (Passenger)
            var user = await _authService.LoginUserAsync(model.Identifier, model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "رقم الهاتف/البريد أو كلمة المرور غير صحيحة.");
                return View("UserLogin", model);
            }

            HttpContext.Session.SetInt32("UserId",   user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? string.Empty);
            HttpContext.Session.SetString("UserEmail", user.Email ?? string.Empty);

            if (!string.IsNullOrEmpty(user.ProfileImage))
                HttpContext.Session.SetString("ProfileImage", user.ProfileImage);

            _logger.LogInformation("User {Identifier} logged in successfully.", model.Identifier);

            return RedirectToAction("Index", "Dashboard");
        }

        // ─────────────────────────────────────────────────────────────────
        //  User (Passenger) Register
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/user-register")]
        [Route("user-register")]
        public IActionResult UserRegister()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [Route("auth/user-register")]
        [Route("user-register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserRegister(UserRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (success, errorMessage) = await _authService.RegisterUserSimplifiedAsync(model);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "حدث خطأ غير متوقع.");
                return View(model);
            }

            TempData["SuccessMessage"] = "تم إنشاء حسابك بنجاح. يمكنك الآن تسجيل الدخول.";
            return RedirectToAction(nameof(Login));
        }

        // ─────────────────────────────────────────────────────────────────
        //  Driver Login (explicit route)
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/driver-login")]
        [Route("driver-login")]
        public IActionResult DriverLogin()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [Route("auth/driver-login")]
        [Route("driver-login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DriverLogin(DriverLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginDriverAsync(model.Identifier, model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "رقم الهاتف/البريد أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId",   user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? string.Empty);
            HttpContext.Session.SetString("UserEmail", user.Email ?? string.Empty);

            if (!string.IsNullOrEmpty(user.ProfileImage))
                HttpContext.Session.SetString("ProfileImage", user.ProfileImage);

            _logger.LogInformation("Driver {Identifier} logged in successfully.", model.Identifier);

            return RedirectToAction("Index", "Dashboard");
        }

        // ─────────────────────────────────────────────────────────────────
        //  Admin Login
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/admin-login")]
        [Route("admin-login")]
        public IActionResult AdminLogin()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [Route("auth/admin-login")]
        [Route("admin-login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginAdminAsync(model.Email, model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId",   user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? string.Empty);
            HttpContext.Session.SetString("UserEmail", user.Email ?? string.Empty);

            _logger.LogInformation("Admin {Email} logged in successfully.", model.Email);

            return RedirectToAction("Index", "Dashboard");
        }

        // ─────────────────────────────────────────────────────────────────
        //  Driver Register
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("auth/register")]
        [Route("register")]
        public IActionResult DriverRegister()
        {
            if (HttpContext.Session.GetInt32("UserId").HasValue)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [Route("auth/register")]
        [Route("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DriverRegister(DriverRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (success, errorMessage) = await _authService.RegisterDriverSimplifiedAsync(model);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "حدث خطأ غير متوقع.");
                return View(model);
            }

            TempData["SuccessMessage"] = "تم تقديم طلب الانضمام ككابتن بنجاح. يرجى التحقق من بريدك الإلكتروني، حيث سيتم إرسال رسالة لتأكيد حسابك وإتمام عملية التسجيل.";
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
