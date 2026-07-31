using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage = "الرجاء إدخال الاسم الرباعي")]
        [Display(Name = "الاسم الرباعي")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال رقم الهاتف (واتساب)")]
        [Display(Name = "رقم الهاتف")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال كلمة المرور")]
        [StringLength(100, ErrorMessage = "يجب أن لا تقل كلمة المرور عن {2} أحرف.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "تأكيد كلمة المرور")]
        [Compare("Password", ErrorMessage = "كلمة المرور غير متطابقة.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
