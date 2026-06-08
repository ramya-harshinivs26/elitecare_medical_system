using Microsoft.AspNetCore.Identity;

namespace MedicalInsurance.Domain.Entities
{ 
    /// <summary>
    /// Application user for user login and role based access
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string RoleType { get; set; } = string.Empty; // Insuree, Hospital, InsuranceAdmin
        
        // Navigation properties based on role
        public string? InsureeNumber { get; set; } // If role is Insuree
        public string? HospitalCode { get; set; }  // If role is Hospital
    }
}
