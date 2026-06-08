using System;
using System.ComponentModel.DataAnnotations;
using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Application.DTO
{
    public class UpdateInsureeDTO
    {
        [Required]
        public string InsureeNumber { get; set; } = string.Empty;
        
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public BloodType BloodGroup { get; set; }

        public MaritalStatus MaritalStatus { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string EmergencyContactName { get; set; } = string.Empty;
        public string AlternatePhoneNumber { get; set; } = string.Empty;

        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public IdentityProofType IdentityProofType { get; set; }
        public string IdentityProofNumber { get; set; } = string.Empty;

        public string EmergencyContactPhone { get; set; } = string.Empty;
        public RelationshipType EmergencyContactRelationship { get; set; }
    }
}
