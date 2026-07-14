using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Models
{
    public class DashboardViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public bool IsActive { get; set; }
        public string? ProfileImage { get; set; }
        public int VehicleCount { get; set; }
        public int UploadedFilesCount { get; set; }
        public List<DashboardPaymentDto> RecentPayments { get; set; } = new();
    }

    public class DashboardPaymentDto
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = null!;
        public string PaymentStatus { get; set; } = null!;
        public DateTime? PaymentDate { get; set; }
    }
}
