using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.ClaimReview;

/// <summary>
/// Represents a response to a claim query.
/// </summary>
public class RespondClaimQueryDTO
{
    /// <summary>
    /// Claim query identifier.
    /// </summary>
    [Required]
    public int ClaimQueryId { get; set; }

    /// <summary>
    /// Query response.
    /// </summary>
    [Required]
    [MaxLength(2000)]
    public string ResponseText { get; set; } = string.Empty;

    /// <summary>
    /// User responding to the query.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string RespondedByUserId { get; set; } = string.Empty;
}