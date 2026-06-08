using MedicalInsurance.Application.DTOs.Reporting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces;

public interface IReportRepository
{
    Task<List<MonthlyClaimReportDTO>> GetMonthlyClaimsSummaryAsync(ReportFilterDTO filter);
    Task<List<MonthlySettlementReportDTO>> GetMonthlySettlementsSummaryAsync(ReportFilterDTO filter);
    Task<DashboardMetricsDTO> GetDashboardMetricsAsync();
    Task<List<MonthlyClaimReportDTO>> GetClaimsByStatusAsync(string status);
}
