using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Enums;

public enum DocumentType
{
    ClaimForm = 1,

    HospitalBill = 2,

    DischargeSummary = 3,

    MedicalPrescription = 4,

    LabReport = 5,

    IdentityProof = 6,

    PolicyCopy = 7,

    Other = 8,

    QueryResponseDocument = 9
}
