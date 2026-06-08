using System;

namespace MedicalInsurance.Application.DTOs.Reporting;
/// <summary>
///
/// </summary>
public class MonthlyClaimReportDTO
{
    public string ClaimNumber { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string InsureeNumber { get; set; } = string.Empty;
    public DateTime ClaimDate { get; set; }
    public decimal ClaimAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public string ClaimStatus { get; set; } = string.Empty;
    public string PolicyCategoryName { get; set; } = string.Empty;
    public string PolicyPlanName { get; set; } = string.Empty;
}
