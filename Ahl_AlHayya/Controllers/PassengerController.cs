using Ahl_AlHayya.Models;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    public class PassengerController : Controller
    {
        private readonly IPassengerService _passengerService;
        private readonly ILogger<PassengerController> _logger;

        public PassengerController(IPassengerService passengerService, ILogger<PassengerController> logger)
        {
            _passengerService = passengerService;
            _logger = logger;
        }

        [HttpGet]
        [Route("passenger/services")]
        public IActionResult Services()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        [Route("passenger/book")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(BookingRequestViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "الرجاء تعبئة جميع الحقول المطلوبة.";
                return View("Services", model);
            }

            var (success, errorMessage) = await _passengerService.CreateBookingRequestAsync(userId.Value, model);

            if (success)
            {
                TempData["SuccessMessage"] = "تم استلام طلب الحجز بنجاح! سيتم تعيين سائق قريباً.";
            }
            else
            {
                TempData["ErrorMessage"] = errorMessage ?? "حدث خطأ أثناء إنشاء الحجز.";
            }

            return RedirectToAction(nameof(Services));
        }

        [HttpGet]
        [Route("passenger/create-shipment")]
        public IActionResult CreateShipment()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        [Route("passenger/create-shipment")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateShipment(CreateShipmentViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            // Conditional validation based on PaymentMethod
            if (model.PaymentMethod == "wallet" && string.IsNullOrWhiteSpace(model.WalletNumber))
            {
                ModelState.AddModelError(nameof(model.WalletNumber), "الرجاء إدخال رقم هاتف المحفظة.");
            }
            else if (model.PaymentMethod == "card" && string.IsNullOrWhiteSpace(model.CardNumber))
            {
                ModelState.AddModelError(nameof(model.CardNumber), "الرجاء إدخال رقم البطاقة البنكية.");
            }
            else if (model.PaymentMethod == "bank" && string.IsNullOrWhiteSpace(model.BankIBAN))
            {
                ModelState.AddModelError(nameof(model.BankIBAN), "الرجاء إدخال رقم الحساب الدولي (IBAN).");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, errorMessage) = await _passengerService.CreateShipmentRequestAsync(userId.Value, model);

            if (success)
            {
                TempData["SuccessMessage"] = "تم استلام طلب الشحن بنجاح!";
                return RedirectToAction(nameof(CreateShipment));
            }
            else
            {
                TempData["ErrorMessage"] = errorMessage ?? "حدث خطأ أثناء إنشاء طلب الشحن.";
                return View(model);
            }
        }

        [HttpGet]
        [Route("passenger/orders")]
        public async Task<IActionResult> Orders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var viewModel = await _passengerService.GetPassengerOrdersAsync(userId.Value);
            return View(viewModel);
        }

        [HttpPost]
        [Route("passenger/create-deposit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDeposit(PassengerDepositViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "الرجاء تأكد من صحة البيانات المُدخلة.";
                return RedirectToAction(nameof(Orders));
            }

            var (success, errorMessage) = await _passengerService.CreateDepositRequestAsync(userId.Value, model);
            if (success)
            {
                TempData["SuccessMessage"] = "تم تقديم طلب الشحن بنجاح وهو قيد الانتظار.";
            }
            else
            {
                TempData["ErrorMessage"] = errorMessage ?? "حدث خطأ أثناء تقديم طلب الشحن.";
            }

            return RedirectToAction(nameof(Orders));
        }

        [HttpGet]
        [Route("passenger/contact")]
        [Route("contact")]
        public IActionResult Contact()
        {
            var userName = HttpContext.Session.GetString("UserName");
            var model = new ContactViewModel();
            if (!string.IsNullOrEmpty(userName))
            {
                model.FullName = userName;
            }

            return View(model);
        }

        [HttpPost]
        [Route("passenger/contact")]
        [Route("contact")]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["SuccessMessage"] = "تم إرسال رسالتك بنجاح! وسنتواصل معك قريباً.";
            return RedirectToAction(nameof(Contact));
        }
    }
}
