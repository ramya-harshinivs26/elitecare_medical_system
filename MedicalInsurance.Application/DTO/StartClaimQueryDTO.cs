using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.ClaimReview;

/// <summary>
/// Represents a request to start claim review.
/// </summary>
public class StartClaimQueryDTO
{
    /// <summary>
    /// Claim number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;

    /// <summary>
    /// Reviewer starting review.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string ReviewerUserId { get; set; } = string.Empty;

    public string QueryText { get; set; } = string.Empty;   
}