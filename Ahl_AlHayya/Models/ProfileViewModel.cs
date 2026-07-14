using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class ProfileViewModel
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(150, ErrorMessage = "الاسم لا يتجاوز 150 حرف")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(150)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        public string? ProfileImage { get; set; }
    }
}
