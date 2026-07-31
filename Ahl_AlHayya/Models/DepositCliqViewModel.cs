using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class DepositCliqViewModel
    {
        [Required(ErrorMessage = "الرجاء إدخال المبلغ المراد شحنه.")]
        [Range(0.1, 10000, ErrorMessage = "الرجاء إدخال مبلغ صحيح أكبر من 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "اختر طريقة المعرف التي استخدمتها.")]
        public string IdentifierType { get; set; } = "alias"; // "alias" or "phone"

        public string? SenderAlias { get; set; }

        public string? SenderPhone { get; set; }

        public string? ReferenceNumber { get; set; }

        public IFormFile? ReceiptFile { get; set; }

        // Company CliQ Info for presentation
        public string CompanyAlias { get; set; } = "HEYA2026";
        public string CompanyPhone { get; set; } = "0780000000";
        public string CompanyName { get; set; } = "شركة أهل الهية لنقل الركاب";
    }
}
