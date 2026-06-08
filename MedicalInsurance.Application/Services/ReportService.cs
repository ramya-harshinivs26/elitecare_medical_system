using MedicalInsurance.Application.DTOs.Reporting;
using MedicalInsurance.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    public async Task<List<MonthlyClaimReportDTO>> GetMonthlyClaimsSummaryAsync(ReportFilterDTO filter)
    {
        return await _reportRepository.GetMonthlyClaimsSummaryAsync(filter);
    }

    public async Task<List<MonthlySettlementReportDTO>> GetMonthlySettlementsSummaryAsync(ReportFilterDTO filter)
    {
        return await _reportRepository.GetMonthlySettlementsSummaryAsync(filter);
    }

    public async Task<DashboardMetricsDTO> GetDashboardMetricsAsync()
    {
        return await _reportRepository.GetDashboardMetricsAsync();
    }

    public async Task<List<MonthlyClaimReportDTO>> GetClaimsByStatusAsync(string status)
    {
        return await _reportRepository.GetClaimsByStatusAsync(status);
    }
}
