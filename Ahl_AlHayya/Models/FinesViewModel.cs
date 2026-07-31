using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Models
{
    public class FinesViewModel
    {
        public List<FineItemViewModel> UnpaidFines { get; set; } = new();
        public List<FineItemViewModel> PaidFines { get; set; } = new();

        public decimal TotalUnpaidAmount { get; set; }
        public bool HasUnpaidFines => UnpaidFines.Count > 0;
    }

    public class FineItemViewModel
    {
        public int FineId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = null!;
        public bool IsPaid { get; set; }
        public DateTime CreatedAt { get; set; }
        public string DateText { get; set; } = null!;
    }
}
