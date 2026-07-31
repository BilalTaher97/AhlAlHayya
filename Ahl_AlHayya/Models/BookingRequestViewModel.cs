using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class BookingRequestViewModel
    {
        [Required(ErrorMessage = "الرجاء اختيار نوع الخدمة")]
        [Display(Name = "نوع الخدمة")]
        public string ServiceType { get; set; } = "مشاوير عادية";

        [Required(ErrorMessage = "الرجاء إدخال نقطة الانطلاق")]
        [Display(Name = "نقطة الانطلاق")]
        public string PickupLocation { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال الوجهة المقصودة")]
        [Display(Name = "الوجهة المقصودة")]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء تحديد موعد الرحلة")]
        [Display(Name = "موعد الرحلة")]
        public DateTime TripDate { get; set; }
    }
}
