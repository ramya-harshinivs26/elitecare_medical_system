using MedicalInsurance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Domain.Entities
{ 
    /// <summary>
    /// InsureeEntity represents the insuree fields and properties.
    /// </summary>
    public class InsureeEntity : BaseEntity
    {
        ///<summary>
        ///Represents basic information fields of the insuree.
        ///</summary> 
        [Key]
        [MaxLength(20)]
        public string InsureeNumber { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public BloodType BloodGroup { get; set; }

        public MaritalStatus MaritalStatus { get; set; } 

        ///<summary>
        ///Represents contact information fields of the insuree.
        ///</summary>
        public string PhoneNumber { get; set; } = string.Empty;

        public string AlternatePhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        ///<summary>
        ///Represents address information fields of the insuree.
        ///</summary>
        public string AddressLine1 { get; set; } = string.Empty;

        public string AddressLine2 { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        ///<summary>
        ///Represents Govt / KYC information fields of the insuree.
        ///</summary>
        public IdentityProofType IdentityProofType { get; set; }
        public string IdentityProofNumber { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; }

        /// <summary>
        /// Represents emergency contact information fields of the insuree.
        /// </summary>
        public string EmergencyContactName { get; set; } = string.Empty;

        public RelationshipType EmergencyContactRelationship { get; set; } 

        public string EmergencyContactPhone { get; set; } = string.Empty;


        ///<summary>
        ///Allowing access to all policies associated with this insuree with navigation property of the policy entity
        ///</summary>
        public ICollection<CustomerPolicyEntity> Policies { get; set; }

        public InsureeEntity()
        {
            Policies = new List<CustomerPolicyEntity>();
        }

        public ICollection<ClaimEntity> Claims { get; set; }
            = new HashSet<ClaimEntity>();

        public ICollection<MedicalHistoryEntity>MedicalHistories { get;  set; }
     = new List<MedicalHistoryEntity>();
    }
}