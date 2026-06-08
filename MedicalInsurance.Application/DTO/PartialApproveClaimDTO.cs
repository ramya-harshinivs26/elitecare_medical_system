using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.ClaimReview;

/// <summary>
/// Represents a request to partially approve a claim.
/// </summary>
public class PartialApproveClaimDTO
{
    /// <summary>
    /// Claim number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;

    /// <summary>
    /// Requested claim amount.
    /// </summary>
    [Range(0.01, double.MaxValue)]
    public decimal RequestedAmount { get; set; }

    /// <summary>
    /// Approved claim amount.
    /// </summary>
    [Range(0.01, double.MaxValue)]
    public decimal ApprovedAmount { get; set; }

    /// <summary>
    /// Reason for partial approval.
    /// </summary>
    [Required]
    [MaxLength(1000)]
    public string Remarks { get; set; } = string.Empty;

    /// <summary>
    /// Reviewer performing approval.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string ReviewerUserId { get; set; } = string.Empty;
}