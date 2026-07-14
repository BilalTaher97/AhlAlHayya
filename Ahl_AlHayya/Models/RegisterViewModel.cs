using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    /// <summary>
    /// ViewModel for the user registration form.
    /// Handles both Passenger and Driver registration in a single flow.
    /// </summary>
    public class RegisterViewModel
    {
        // ──────────────────────────────────────────────
        //  Personal Information
        // ──────────────────────────────────────────────

        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(150, ErrorMessage = "الاسم لا يتجاوز 150 حرف")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "اسم المستخدم مطلوب")]
        [StringLength(100, ErrorMessage = "اسم المستخدم لا يتجاوز 100 حرف")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(150)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        [StringLength(20, ErrorMessage = "الرقم الوطني لا يتجاوز 20 خانة")]
        public string? NationalId { get; set; }

        // ──────────────────────────────────────────────
        //  Account Security
        // ──────────────────────────────────────────────

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
        [Compare("Password", ErrorMessage = "كلمتا المرور غير متطابقتين")]
        public string ConfirmPassword { get; set; } = null!;

        // ──────────────────────────────────────────────
        //  Profile & Identity Images
        // ──────────────────────────────────────────────

        public IFormFile? Avatar { get; set; }
        public IFormFile? IdFront { get; set; }
        public IFormFile? IdBack { get; set; }

        // ──────────────────────────────────────────────
        //  Vehicle Information (optional — for drivers)
        // ──────────────────────────────────────────────

        public string? CarMake { get; set; }
        public string? CarModel { get; set; }

        [Range(1990, 2026, ErrorMessage = "سنة الصنع يجب أن تكون بين 1990 و 2026")]
        public int? CarYear { get; set; }

        public string? LicensePlate { get; set; }

        [Range(1, 50, ErrorMessage = "عدد المقاعد غير صحيح")]
        public int? NumberOfSeats { get; set; }

        public string? CarType { get; set; }

        // Terms acceptance (validated on the client side via `required` attribute)
        public bool Terms { get; set; }
    }
}
