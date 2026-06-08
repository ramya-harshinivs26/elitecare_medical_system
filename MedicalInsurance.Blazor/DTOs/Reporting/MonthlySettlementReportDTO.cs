using System;

namespace MedicalInsurance.Application.DTOs.Reporting;

public class MonthlySettlementReportDTO
{
    public string SettlementNumber { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal SettlementAmount { get; set; }
    public DateTime SettlementDate { get; set; }
    public string SettlementStatus { get; set; } = string.Empty;
    public string PolicyCategoryName { get; set; } = string.Empty;
    public string PolicyPlanName { get; set; } = string.Empty;
}
