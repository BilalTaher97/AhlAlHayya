using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class WithdrawViewModel
    {
        [Required(ErrorMessage = "يرجى اختيار الجهة المستقبلة.")]
        public string RecipientType { get; set; } = null!;

        [Required(ErrorMessage = "يرجى إدخال رقم المحفظة أو المعرّف.")]
        [MaxLength(150)]
        public string AccountNumber { get; set; } = null!;

        [Required(ErrorMessage = "يرجى إدخال المبلغ.")]
        [Range(10, 10000, ErrorMessage = "الحد الأدنى للسحب 10 د.أ والحد الأقصى 10,000 د.أ.")]
        public decimal Amount { get; set; }

        // Read-only — passed from controller to show current balance
        public decimal WithdrawableBalance { get; set; }

        // Past requests for this user
        public List<WithdrawalRequestItem> PastRequests { get; set; } = new();
    }

    public class WithdrawalRequestItem
    {
        public int RequestId { get; set; }
        public string RecipientType { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
