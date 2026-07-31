using Ahl_AlHayya.Models;
using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ahl_AlHayya.Controllers
{
    public class BalanceController : Controller
    {
        private readonly IBalanceService _balanceService;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<BalanceController> _logger;

        public BalanceController(IBalanceService balanceService, IWebHostEnvironment env, ILogger<BalanceController> logger)
        {
            _balanceService = balanceService;
            _env = env;
            _logger = logger;
        }

        // ─────────────────────────────────────────────────────────────────
        //  Overview Page
        // ─────────────────────────────────────────────────────────────────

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

        // ─────────────────────────────────────────────────────────────────
        //  Withdrawal Request Page
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("balance/withdraw")]
        public async Task<IActionResult> Withdraw()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _balanceService.GetWithdrawPageAsync(userId.Value);
            return View(model);
        }

        [HttpPost]
        [Route("balance/withdraw")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(WithdrawViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                // Re-fill read-only data
                var fresh = await _balanceService.GetWithdrawPageAsync(userId.Value);
                model.WithdrawableBalance = fresh.WithdrawableBalance;
                model.PastRequests        = fresh.PastRequests;
                return View(model);
            }

            var (success, message) = await _balanceService.SubmitWithdrawalAsync(userId.Value, model);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                var fresh = await _balanceService.GetWithdrawPageAsync(userId.Value);
                model.WithdrawableBalance = fresh.WithdrawableBalance;
                model.PastRequests        = fresh.PastRequests;
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Withdraw));
        }

        // ─────────────────────────────────────────────────────────────────
        //  Transactions Log Page
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("balance/transactions")]
        public async Task<IActionResult> Transactions()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _balanceService.GetTransactionsAsync(userId.Value);
            return View(model);
        }

        // ─────────────────────────────────────────────────────────────────
        //  Deposit Selection Page
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("deposit")]
        [Route("balance/deposit")]
        public IActionResult Deposit()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            return View(new DepositViewModel());
        }

        [HttpPost]
        [Route("deposit")]
        [Route("balance/deposit")]
        [ValidateAntiForgeryToken]
        public IActionResult Deposit(DepositViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Route based on payment method
            switch (model.PaymentMethod)
            {
                case "clic":
                    return RedirectToAction("DepositCliq", new { amount = model.Amount });
                case "zain":
                case "card":
                default:
                    // For now, redirect to Cliq as the main implemented method, 
                    // or show a coming soon message using TempData
                    TempData["SuccessMessage"] = "بوابة الدفع قيد التطوير. تم تحويلك إلى الدفع عبر CliQ كخيار بديل.";
                    return RedirectToAction("DepositCliq", new { amount = model.Amount });
            }
        }

        // ─────────────────────────────────────────────────────────────────
        //  CliQ Deposit Page
        // ─────────────────────────────────────────────────────────────────

        [HttpGet]
        [Route("deposit/cliq")]
        [Route("balance/deposit/cliq")]
        public IActionResult DepositCliq([FromQuery] decimal? amount)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = new DepositCliqViewModel();
            if (amount.HasValue && amount.Value > 0)
            {
                model.Amount = amount.Value;
            }

            return View(model);
        }

        [HttpPost]
        [Route("deposit/cliq")]
        [Route("balance/deposit/cliq")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DepositCliq(DepositCliqViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? savedImagePath = null;
            if (model.ReceiptFile != null && model.ReceiptFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "receipts");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.ReceiptFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ReceiptFile.CopyToAsync(stream);
                }

                savedImagePath = $"/uploads/receipts/{fileName}";
            }

            var (success, message) = await _balanceService.SubmitCliqDepositAsync(userId.Value, model, savedImagePath);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
