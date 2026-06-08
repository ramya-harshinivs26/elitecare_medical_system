using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.Reporting;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MedicalInsurance.Blazor.Services;

public class ReportApiClientService
{
    private readonly HttpClient _httpClient;

    public ReportApiClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MonthlyClaimReportDTO>> GetMonthlyClaimsAsync(ReportFilterDTO filter)
    {
        var query = $"?StartDate={filter.StartDate?.ToString("yyyy-MM-dd")}&EndDate={filter.EndDate?.ToString("yyyy-MM-dd")}&ClaimStatus={filter.ClaimStatus}&PolicyCategoryName={filter.PolicyCategoryName}&PolicyPlanName={filter.PolicyPlanName}";
        return await _httpClient.GetFromJsonAsync<List<MonthlyClaimReportDTO>>($"api/Report/monthly-claims{query}") ?? new List<MonthlyClaimReportDTO>();
    }

    public async Task<List<MonthlySettlementReportDTO>> GetMonthlySettlementsAsync(ReportFilterDTO filter)
    {
        var query = $"?StartDate={filter.StartDate?.ToString("yyyy-MM-dd")}&EndDate={filter.EndDate?.ToString("yyyy-MM-dd")}&SettlementStatus={filter.SettlementStatus}&PolicyCategoryName={filter.PolicyCategoryName}&PolicyPlanName={filter.PolicyPlanName}";
        return await _httpClient.GetFromJsonAsync<List<MonthlySettlementReportDTO>>($"api/Report/monthly-settlements{query}") ?? new List<MonthlySettlementReportDTO>();
    }

    public async Task<DashboardMetricsDTO> GetDashboardMetricsAsync()
    {
        var response = await _httpClient.GetAsync("api/Report/dashboard-metrics");

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DashboardMetricsDTO>();
    }
}
