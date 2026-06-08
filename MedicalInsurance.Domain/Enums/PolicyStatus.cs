using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Enums
{
    /// <summary>
    /// Represents the PolicyStatus enumeration,
    /// which defines the possible statuses of a policy in the medical insurance domain.
    /// </summary>
    public enum PolicyStatus
    {
        Draft = 1,
        PaymentPending = 2,
        Active = 3,
        Expired = 4,
        Cancelled = 5,
        PendingApproval = 6
    }

}
