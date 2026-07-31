using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class DriverLoginViewModel
    {
        [Required(ErrorMessage = "رقم الهاتف أو البريد الإلكتروني مطلوب")]
        public string Identifier { get; set; } = null!;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        public string Password { get; set; } = null!;
    }
}
