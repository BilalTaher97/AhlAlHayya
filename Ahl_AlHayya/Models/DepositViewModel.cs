using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class DepositViewModel
    {
        [Required(ErrorMessage = "الرجاء اختيار طريقة الشحن")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "الرجاء إدخال المبلغ")]
        [Range(1, 10000, ErrorMessage = "المبلغ يجب أن يكون بين 1 و 10000")]
        public decimal Amount { get; set; }
    }
}
