using System;

namespace RetailerLedger.Core.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public string? OldValues { get; set; } // Storing as JSON string
        public string? NewValues { get; set; } // Storing as JSON string
        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

        // Foreign key for the user who performed the action
        public string PerformedByUserId { get; set; } = string.Empty;
        public virtual ApplicationUser PerformedByUser { get; set; } = null!;
    }
}
