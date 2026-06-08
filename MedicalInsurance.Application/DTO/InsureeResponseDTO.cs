using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Domain.Enums;
public class InsureeResponseDTO
{
    public string InsureeNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; } 
    public BloodType BloodGroup { get; set; }
    public MaritalStatus MaritalStatus { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;
    public string AlternatePhoneNumber { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public RelationshipType EmergencyContactRelationship { get; set; }

    public IdentityProofType IdentityProofType { get; set; }
    public string IdentityProofNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string AddressLine1 { get; set; } = string.Empty;
    public string AddressLine2 { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public DateTime RegistrationDate { get; set; }

    public List<string> PolicyNumbers { get; set; } = new List<string>();
}
