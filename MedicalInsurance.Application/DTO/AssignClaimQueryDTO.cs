namespace MedicalInsurance.Application.DTOs.ClaimReview;

/// <summary>
/// Assigns a claim query to a reviewer/officer.
/// </summary>
public class AssignClaimQueryDTO
{
    /// <summary>
    /// Claim number.
    /// </summary>
    public string ClaimNumber { get; set; }
        = string.Empty;

    /// <summary>
    /// Query identifier.
    /// </summary>
    public int ClaimQueryId { get; set; }

    /// <summary>
    /// Assigned user.
    /// </summary>
    public string AssignedToUserId { get; set; }
        = string.Empty;

    /// <summary>
    /// User performing assignment.
    /// </summary>
    public string AssignedByUserId { get; set; }
        = string.Empty;

    /// <summary>
    /// Assignment remarks.
    /// </summary>
    public string? Remarks { get; set; }
}