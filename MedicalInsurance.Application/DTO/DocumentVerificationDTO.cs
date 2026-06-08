using System.ComponentModel.DataAnnotations;
using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Application.DTO;

/// <summary>
/// Represents document verification information.
/// </summary>
public class DocumentVerificationDTO 
{
    /// <summary>
    /// Claim document identifier.
    /// </summary>
    public int ClaimDocumentId { get; set; }

    /// <summary>
    /// Verification status.
    /// </summary>
    public DocumentVerificationStatus VerificationStatus { get; set; }

    /// <summary>
    /// Verification remarks.
    /// </summary>
    [MaxLength(1000)]
    public string? Remarks { get; set; }

    /// <summary>
    /// Reviewer verifying document.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string VerifiedByUserId { get; set; } = string.Empty;
}