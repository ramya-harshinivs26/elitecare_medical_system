using System;
using System.Collections.Generic;

namespace MedicalInsurance.Domain.Entities
{
    public class Hospital
    {
/*        public int HospitalId { get; set; }
 *        
 *        
*/      ///<summary>
        //Hospital code is atuo generated...
        ///</summary> 
        public string HospitalCode { get; set; } = string.Empty;
        public string HospitalName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public ICollection<HospitalUser> HospitalUsers { get; set; } = new List<HospitalUser>();
        public ICollection<ClaimEntity> Claims { get; set; } = new List<ClaimEntity>();
    }
}
