using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Enums
{

        /// <summary>
        /// Represents the verification status of a claim document.
        /// </summary>
        public enum DocumentVerificationStatus
        {
        Pending = 1,

        UnderVerification = 2,

        Verified = 3,

        PartiallyVerified = 4,

        QueryRaised = 5,

        Rejected = 6
    }
}
