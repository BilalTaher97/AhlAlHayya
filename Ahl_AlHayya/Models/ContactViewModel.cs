using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "الرجاء إدخال الاسم الكامل")]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال رقم الهاتف")]
        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء اختيار نوع الاستفسار")]
        [Display(Name = "نوع الاستفسار")]
        public string InquiryType { get; set; } = "استفسار عام";

        [Required(ErrorMessage = "الرجاء كتابة نص الرسالة")]
        [Display(Name = "نص الرسالة")]
        public string Message { get; set; } = string.Empty;
    }
}
