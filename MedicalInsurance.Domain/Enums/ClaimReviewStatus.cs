using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Enums
{

    /// <summary>
    /// Claim review workflow status.
    /// </summary>
    public enum ClaimReviewStatus
    {
        Assigned = 1,
        UnderReview = 2,
        QueryRaised = 3,
        QueryResponded = 4,
        RecommendedForApproval = 5,
        RecommendedForPartialApproval = 6,
        RecommendedForRejection = 7
    }
}
