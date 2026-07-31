using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "يرجى إدخال كلمة المرور الحالية.")]
        public string CurrentPassword { get; set; } = null!;

        [Required(ErrorMessage = "يرجى إدخال كلمة المرور الجديدة.")]
        [MinLength(8, ErrorMessage = "كلمة المرور يجب أن تكون 8 أحرف على الأقل.")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "يرجى تأكيد كلمة المرور الجديدة.")]
        [Compare("NewPassword", ErrorMessage = "كلمتا المرور غير متطابقتين.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
