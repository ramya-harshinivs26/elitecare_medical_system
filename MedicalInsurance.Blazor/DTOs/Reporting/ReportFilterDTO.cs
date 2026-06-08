using System;

namespace MedicalInsurance.Application.DTOs.Reporting;

public class ReportFilterDTO
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? ClaimStatus { get; set; }
    public string? SettlementStatus { get; set; }
    public string? PolicyCategoryName { get; set; }
    public string? PolicyPlanName { get; set; }
}
