using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RetailerLedger.Core.Entities
{
    public class LedgerEntry
    {
        public int Id { get; set; }
        public LedgerEntryType Type { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ReceiptReference { get; set; }
        public bool IsReconciled { get; set; }

        // Foreign key for the retailer
        public int RetailerId { get; set; }
        public virtual Retailer Retailer { get; set; } = null!;

        // Foreign key for the user who created the entry
        public string CreatedByUserId { get; set; } = string.Empty;
        public virtual ApplicationUser CreatedByUser { get; set; } = null!;
    }
}
