using System;
using System.Collections.Generic;

namespace RetailerLedger.Core.Entities
{
    public class Retailer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Alias { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Foreign key for the assigned agent
        public string? AssignedAgentId { get; set; }
        public virtual ApplicationUser? AssignedAgent { get; set; }

        // Navigation property for ledger entries
        public virtual ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
    }
}
