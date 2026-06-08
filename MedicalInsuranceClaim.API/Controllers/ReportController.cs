using MedicalInsurance.Application.DTOs.Reporting;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "InsuranceAdmin,Finance")]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportController> _logger;

    public ReportController(IReportService reportService, ILogger<ReportController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    [HttpGet("monthly-claims")]
    public async Task<IActionResult> GetMonthlyClaims([FromQuery] ReportFilterDTO filter)
    {
        var data = await _reportService.GetMonthlyClaimsSummaryAsync(filter);
        return Ok(data);
    }

    [HttpGet("monthly-settlements")]
    public async Task<IActionResult> GetMonthlySettlements([FromQuery] ReportFilterDTO filter)
    {
        var data = await _reportService.GetMonthlySettlementsSummaryAsync(filter);
        return Ok(data);
    }

    [HttpGet("dashboard-metrics")]
    public async Task<IActionResult> GetDashboardMetrics()
    {
        _logger.LogInformation("Fetching dashboard metrics");
        try
        {
            var metrics = await _reportService.GetDashboardMetricsAsync();
            _logger.LogInformation("Successfully fetched dashboard metrics");
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch dashboard metrics");
            throw;
        }
    }

    [HttpGet("claims-by-status")]
    public async Task<IActionResult> GetClaimsByStatus([FromQuery] string status)
    {
        if (string.IsNullOrEmpty(status))
            return BadRequest("Status parameter is required.");
            
        var data = await _reportService.GetClaimsByStatusAsync(status);
        return Ok(data);
    }
}
