using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class DriverRegisterViewModel
    {
        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(150)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(150)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "نوع وموديل السيارة مطلوب")]
        [StringLength(250)]
        public string CarDescription { get; set; } = null!;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "كلمة المرور يجب أن تكون 6 خانات على الأقل")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "رخصة القيادة مطلوبة")]
        public IFormFile LicenseFile { get; set; } = null!;

        [Required(ErrorMessage = "رخصة السيارة مطلوبة")]
        public IFormFile RegistrationFile { get; set; } = null!;
    }
}
