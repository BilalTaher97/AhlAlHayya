using System;
using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Data
{
    public class DepositRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        /// <summary>"CliQ" or other</summary>
        public string PaymentMethod { get; set; } = "CliQ";

        /// <summary>"Alias" or "Phone"</summary>
        public string IdentifierType { get; set; } = null!;

        public string SenderIdentifier { get; set; } = null!;

        public string? ReferenceNumber { get; set; }

        public string? ReceiptImagePath { get; set; }

        /// <summary>Pending | Approved | Rejected</summary>
        public string Status { get; set; } = "Pending";

        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
