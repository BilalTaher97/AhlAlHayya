using Ahl_AlHayya.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        [Route("notifications")]
        [Route("notifications/index")]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var model = await _notificationService.GetNotificationsAsync(userId.Value);
            return View(model);
        }

        [HttpPost]
        [Route("notifications/mark-all-read")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            await _notificationService.MarkAllAsReadAsync(userId.Value);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Route("notifications/mark-read/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            await _notificationService.MarkAsReadAsync(id, userId.Value);
            return RedirectToAction(nameof(Index));
        }
    }
}
