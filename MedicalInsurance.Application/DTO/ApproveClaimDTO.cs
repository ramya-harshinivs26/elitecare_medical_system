using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.ClaimReview;

/// <summary>
/// Represents a request to approve a claim.
/// </summary>
public class ApproveClaimDTO
{
    /// <summary>
    /// Claim number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;

    /// <summary>
    /// Approved claim amount.
    /// </summary>
    [Range(0.01, double.MaxValue)]
    public decimal ApprovedAmount { get; set; }

    /// <summary>
    /// Approval remarks.
    /// </summary>
    [MaxLength(1000)]
    public string? Remarks { get; set; }

    /// <summary>
    /// Reviewer performing approval.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string ReviewerUserId { get; set; } = string.Empty;
}
