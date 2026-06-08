using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Domain.Entities;

/// <summary>
/// Represents the verification details of a claim document.
/// Used during claim review to validate uploaded documents.
/// </summary>
public class DocumentVerificationEntity : BaseEntity
{
    /// <summary>
    /// Primary key.
    /// </summary>
    public int DocumentVerificationId { get; set; }

    /// <summary>
    /// Related claim document identifier.
    /// </summary>
    public int ClaimDocumentId { get; set; }

    /// <summary>
    /// Verification status of the document.
    /// </summary>
    public DocumentVerificationStatus VerificationStatus { get; set; }

    /// <summary>
    /// Reviewer who verified the document.
    /// References AspNetUsers table.
    /// </summary>
    public string VerifiedByUserId { get; set; } = string.Empty;

    /// <summary>
    /// Date and time of verification.
    /// </summary>
    public DateTime? VerifiedDate { get; set; }

    /// <summary>
    /// Verification remarks.
    /// </summary>
    public string? Remarks { get; set; }

    /// <summary>
    /// Record creation date.
    /// </summary>
/*    public DateTime CreatedDate { get; set; }
*/
    /// <summary>
    /// Last modification date.
    /// </summary>
/*    public DateTime? UpdatedDate { get; set; }
*/
    #region Navigation Properties

    /// <summary>
    /// Related claim document.
    /// </summary>
    public virtual ClaimDocument ClaimDocument { get; set; } = null!;

    #endregion
}