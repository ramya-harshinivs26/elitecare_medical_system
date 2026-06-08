using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTO;

/// <summary>
/// Represents a query raised during claim review.
/// </summary>
public class RaiseClaimQueryDTO
{
    /// <summary>
    /// Claim number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;

    /// <summary>
    /// Query details.
    /// </summary>
    [Required]
    [MaxLength(2000)]
    public string QueryText { get; set; } = string.Empty;

    /// <summary>
    /// Reviewer raising the query.
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string RaisedByUserId{ get; set; } = string.Empty;
}
