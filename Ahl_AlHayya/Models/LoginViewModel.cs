using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    /// <summary>
    /// ViewModel for the login form.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
