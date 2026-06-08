using FluentAssertions;
using MedicalInsurance.Application.DTOs.Reporting;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Services;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class ReportServiceTests
{
    private readonly Mock<IReportRepository> _repoMock;
    private readonly ReportService _service;

    public ReportServiceTests()
    {
        _repoMock = new Mock<IReportRepository>();
        _service = new ReportService(_repoMock.Object);
    }

    [Fact]
    public async Task GetMonthlyClaimsSummaryAsync_ReturnsSummary()
    {
        var filter = new ReportFilterDTO();
        var data = new List<MonthlyClaimReportDTO> { new MonthlyClaimReportDTO() };
        _repoMock.Setup(r => r.GetMonthlyClaimsSummaryAsync(filter)).ReturnsAsync(data);

        var result = await _service.GetMonthlyClaimsSummaryAsync(filter);

        result.Should().BeEquivalentTo(data);
    }

    [Fact]
    public async Task GetMonthlySettlementsSummaryAsync_ReturnsSummary()
    {
        var filter = new ReportFilterDTO();
        var data = new List<MonthlySettlementReportDTO> { new MonthlySettlementReportDTO() };
        _repoMock.Setup(r => r.GetMonthlySettlementsSummaryAsync(filter)).ReturnsAsync(data);

        var result = await _service.GetMonthlySettlementsSummaryAsync(filter);

        result.Should().BeEquivalentTo(data);
    }

    [Fact]
    public async Task GetDashboardMetricsAsync_ReturnsMetrics()
    {
        var metrics = new DashboardMetricsDTO();
        _repoMock.Setup(r => r.GetDashboardMetricsAsync()).ReturnsAsync(metrics);

        var result = await _service.GetDashboardMetricsAsync();

        result.Should().BeEquivalentTo(metrics);
    }

    [Fact]
    public async Task GetClaimsByStatusAsync_ReturnsClaims()
    {
        var data = new List<MonthlyClaimReportDTO> { new MonthlyClaimReportDTO() };
        _repoMock.Setup(r => r.GetClaimsByStatusAsync("Submitted")).ReturnsAsync(data);

        var result = await _service.GetClaimsByStatusAsync("Submitted");

        result.Should().BeEquivalentTo(data);
    }
}
