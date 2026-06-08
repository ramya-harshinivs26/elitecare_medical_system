using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Enums
{

    public enum ClaimDecision
    {
        Approve = 1,
        PartialApprove = 2,
        Reject = 3,
        RaiseQuery = 4
    }
  
}
