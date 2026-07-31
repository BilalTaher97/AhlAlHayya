using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class PassengerDepositViewModel
    {
        [Required(ErrorMessage = "الرجاء إدخال المبلغ")]
        [Range(0.5, 10000, ErrorMessage = "المبلغ يجب أن يكون بين 0.5 و 10000")]
        [Display(Name = "المبلغ (JOD)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "الرجاء اختيار طريقة الدفع")]
        [Display(Name = "طريقة الدفع")]
        public string PaymentMethod { get; set; } = "نقدي";

        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }

    public class PassengerOrdersViewModel
    {
        public List<DepositOrderItem> PreviousOrders { get; set; } = new();
    }

    public class DepositOrderItem
    {
        public int RequestId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
