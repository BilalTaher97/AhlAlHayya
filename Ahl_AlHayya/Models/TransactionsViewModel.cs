using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Models
{
    public class TransactionsViewModel
    {
        public List<TransactionItemViewModel> Items { get; set; } = new();
    }

    public class TransactionItemViewModel
    {
        public string Type { get; set; } = null!; // "In" or "Out"
        public string Title { get; set; } = null!;
        public string DateText { get; set; } = null!;
        public string ReferenceCode { get; set; } = null!;
        public decimal Amount { get; set; }
        public string IconClass { get; set; } = null!;
    }
}
