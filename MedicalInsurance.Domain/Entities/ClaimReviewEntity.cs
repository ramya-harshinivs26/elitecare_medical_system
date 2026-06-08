using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Domain.Entities;

/// <summary>
/// Stores claim review information.
/// </summary>
public class ClaimReviewEntity : BaseEntity
{
    public int ClaimReviewId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string ReviewerUserId { get; set; } = string.Empty;

    public DateTime ReviewDate { get; set; }

    public ClaimReviewStatus ReviewStatus { get; set; }

    public ClaimDecision Decision { get; set; }

    public decimal ApprovedAmount { get; set; }
    

    public string? ReviewRemarks { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    // Navigation property
    public virtual ClaimEntity Claim { get; set; } = null!;
}
