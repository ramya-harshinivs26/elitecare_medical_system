using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Enums
{
    /// <summary>
    /// Represents the IdentityProofType enumeration, 
    /// which defines the types of identity proofs that can be used for insurees in the medical insurance domain.
    /// </summary>
    public enum IdentityProofType
        {
            Aadhaar = 1,
            PAN = 2,
            Passport = 3,
            DrivingLicense = 4,
            VoterID = 5
        }
    
}
