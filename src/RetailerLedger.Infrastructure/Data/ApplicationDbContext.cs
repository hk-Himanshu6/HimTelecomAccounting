using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RetailerLedger.Core.Entities;

namespace RetailerLedger.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Retailer> Retailers { get; set; }
        public DbSet<LedgerEntry> LedgerEntries { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Retailer entity as per PRD requirements
            builder.Entity<Retailer>(entity =>
            {
                // Unique constraints for PhoneNumber and Alias
                entity.HasIndex(r => r.PhoneNumber).IsUnique();
                entity.HasIndex(r => r.Alias).IsUnique();

                // Configure the relationship to the assigned agent (an ApplicationUser)
                entity.HasOne(r => r.AssignedAgent)
                      .WithMany(u => u.AssignedRetailers)
                      .HasForeignKey(r => r.AssignedAgentId)
                      .OnDelete(DeleteBehavior.SetNull); // If an agent is deleted, the retailer is unassigned.
            });

            // Configure LedgerEntry entity
            builder.Entity<LedgerEntry>(entity =>
            {
                // Configure the relationship to the Retailer
                entity.HasOne(le => le.Retailer)
                      .WithMany(r => r.LedgerEntries)
                      .HasForeignKey(le => le.RetailerId)
                      .OnDelete(DeleteBehavior.Cascade); // Deleting a retailer deletes their ledger entries.

                // Configure the relationship to the user who created the entry
                entity.HasOne(le => le.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(le => le.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a user if they have created ledger entries.
            });

            // Configure AuditLog entity
            builder.Entity<AuditLog>(entity =>
            {
                // Configure the relationship to the user who performed the action
                entity.HasOne(al => al.PerformedByUser)
                      .WithMany()
                      .HasForeignKey(al => al.PerformedByUserId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a user if they have performed audited actions.
            });
        }
    }
}
