

namespace MedicalInsuranceClaim.Domain.Enums
{
    /// <summary>
    /// Represents every possible lifecycle state of an insurance claim.
    /// Transitions are enforced by the service layer state machine —
    /// not all transitions are valid (e.g. Settled cannot go back to Submitted).
    /// </summary>
    public enum ClaimStatus
    {
        /// <summary>Claim saved but not yet formally submitted.</summary>
        Draft = 1,

        /// <summary>Claim formally submitted — awaiting review.</summary>
        Submitted = 2,

        /// <summary>Claim picked up by insurance reviewer — under active review.</summary>
        UnderReview = 3,

        /// <summary>
        /// Reviewer raised a query — waiting for response from insuree/hospital.
        /// FIX: Added — required for Module 3 review workflow.
        /// </summary>
        QueryRaised = 4,

        /// <summary>Claim fully approved — full claimed amount to be paid.</summary>
        Approved = 5,

        /// <summary>
        /// Claim partially approved — a portion of the claimed amount approved.
        /// FIX: Added — Module 3 requires Approve / PartiallyApprove / Reject.
        /// </summary>
        PartiallyApproved = 6,

        /// <summary>Claim rejected — reason recorded in RejectionReason field.</summary>
        Rejected = 7,

        /// <summary>Settlement completed — payment processed and recorded.</summary>
        Settled = 8
    }
}