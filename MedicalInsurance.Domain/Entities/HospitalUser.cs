using System;

namespace MedicalInsurance.Domain.Entities
{ 
    /// <summary>
    /// Stores the hospital details to create and submit the claims
    /// </summary>
    public class HospitalUser
    {
        public int HospitalUserId { get; set; }
        public int HospitalId { get; set; }
        public string UserId { get; set; } = string.Empty; // FK to Identity User (ApplicationUser.Id)
        
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public Hospital? Hospital { get; set; }
    }
}
