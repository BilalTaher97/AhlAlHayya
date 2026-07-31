namespace Ahl_AlHayya.Data
{
    public class WithdrawalRequest
    {
        public int RequestId { get; set; }
        public int UserId { get; set; }

        /// <summary>"ZainCash" or "CliQ"</summary>
        public string RecipientType { get; set; } = null!;

        public string AccountNumber { get; set; } = null!;
        public decimal Amount { get; set; }

        /// <summary>Pending | Approved | Rejected</summary>
        public string Status { get; set; } = "Pending";

        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
