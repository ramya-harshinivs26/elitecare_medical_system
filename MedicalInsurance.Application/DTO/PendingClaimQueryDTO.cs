using System;

namespace MedicalInsurance.Application.DTO;

/// <summary>
/// Represents a pending claim query with claim context.
/// </summary>
public class PendingClaimQueryDTO
{
    public int ClaimQueryId { get; set; }
    public string ClaimNumber { get; set; } = string.Empty;
    public decimal ClaimAmount { get; set; }
    public string QueryText { get; set; } = string.Empty;
    public DateTime QueryRaisedDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
