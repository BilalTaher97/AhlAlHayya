using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class CreateShipmentViewModel
    {
        [Required(ErrorMessage = "تفاصيل الطرد/نوع الشحنة مطلوبة.")]
        [StringLength(200, ErrorMessage = "تفاصيل الطرد يجب أن لا تتجاوز 200 حرف.")]
        public string ItemDetails { get; set; } = null!;

        [Required(ErrorMessage = "وزن الشحنة مطلوب.")]
        [Range(0.1, 10000.0, ErrorMessage = "الوزن يجب أن يكون أكبر من 0.")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "موقع الاستلام/نقطة الانطلاق مطلوبة.")]
        [StringLength(250, ErrorMessage = "موقع الاستلام يجب أن لا يتجاوز 250 حرف.")]
        public string PickupLocation { get; set; } = null!;

        [Required(ErrorMessage = "عنوان المستلم/الوجهة المقصودة مطلوب.")]
        [StringLength(250, ErrorMessage = "عنوان المستلم يجب أن لا يتجاوز 250 حرف.")]
        public string Destination { get; set; } = null!;

        [Required(ErrorMessage = "طريقة الدفع والربط المالي مطلوبة.")]
        public string PaymentMethod { get; set; } = null!; // wallet, card, bank

        public string? WalletNumber { get; set; }
        public string? CardNumber { get; set; }
        public string? BankIBAN { get; set; }
    }
}
