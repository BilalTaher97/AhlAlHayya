using System;

namespace Ahl_AlHayya.Data
{
    public class Fine
    {
        public int FineId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = null!;
        public bool IsPaid { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
