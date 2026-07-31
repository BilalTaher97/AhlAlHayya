using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class UserLoginViewModel
    {
        [Required(ErrorMessage = "الرجاء إدخال رقم الهاتف أو البريد الإلكتروني")]
        [Display(Name = "رقم الهاتف أو البريد الإلكتروني")]
        public string Identifier { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال كلمة المرور")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;
    }
}
