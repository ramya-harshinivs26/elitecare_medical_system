using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.ClaimReview;

/// <summary>
/// Represents a request to reject a claim.
/// </summary>
public class RejectClaimDTO
{
    /// <summary>
    /// Claim number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;

    /// <summary>
    /// Rejection reason.
    /// </summary>
    [Required]
    [MaxLength(1000)]
    public string RejectionReason { get; set; } = string.Empty;

    /// <summary>
    /// Reviewer performing rejection.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string ReviewerUserId { get; set; } = string.Empty;
}