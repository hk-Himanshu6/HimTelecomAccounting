using Microsoft.AspNetCore.Identity;

namespace RetailerLedger.Core.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Per the PRD, no additional properties are needed for the MVP.
        // Navigation properties for related entities can be added here.
        public virtual ICollection<Retailer> AssignedRetailers { get; set; } = new List<Retailer>();
    }
}
