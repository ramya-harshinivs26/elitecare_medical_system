using MedicalInsurance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.DTO
{
    /// <summary>
    /// Creates Data transfer object for insuree creation. 
    /// This DTO is used to transfer data from the client to the server when creating a new insuree.
    /// </summary>

    public class CreateInsureeDTO
        {
        /// <summary>
        /// It contains all the necessary information required to create an insuree that are available in insuree entity.
        /// </summary>
            public string FirstName { get; set; } = string.Empty;

            public string LastName { get; set; } = string.Empty;

            public DateTime DateOfBirth { get; set; }

            public Gender Gender { get; set; }

            public BloodType BloodGroup { get; set; } 

            public MaritalStatus MaritalStatus { get; set; } 

            // Contact Information
            public string PhoneNumber { get; set; } = string.Empty;

            public string AlternatePhoneNumber { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            // Address
            public string AddressLine1 { get; set; } = string.Empty;

            public string AddressLine2 { get; set; } = string.Empty;

            public string City { get; set; } = string.Empty;
            
            public string State { get; set; } = string.Empty;

            public string PostalCode { get; set; } = string.Empty;

            public string Country { get; set; } = string.Empty;

             // Identity
            public IdentityProofType IdentityProofType { get; set; }
            public string IdentityProofNumber { get; set; } = string.Empty;
      

         // Emergency Contact
            public string EmergencyContactName { get; set; } = string.Empty;

            public RelationshipType EmergencyContactRelationship { get; set; } 
            public string EmergencyContactPhone { get; set; } = string.Empty;

       
        }
    }

