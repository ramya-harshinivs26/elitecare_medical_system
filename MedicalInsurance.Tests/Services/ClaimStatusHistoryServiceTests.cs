using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTOs;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class ClaimStatusHistoryServiceTests
{
    private readonly Mock<IClaimStatusHistoryRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ClaimStatusHistoryService>> _loggerMock;
    private readonly ClaimStatusHistoryService _service;

    public ClaimStatusHistoryServiceTests()
    {
        _repoMock = new Mock<IClaimStatusHistoryRepository>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ClaimStatusHistoryService>>();

        _service = new ClaimStatusHistoryService(
            _repoMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task AddHistoryAsync_AddsHistoryAndSaves()
    {
        await _service.AddHistoryAsync("CLM-1", "Submitted", "UnderReview", "USR-1", "Remarks");

        _repoMock.Verify(r => r.AddAsync(It.Is<ClaimStatusHistory>(h => h.ClaimNumber == "CLM-1" && h.NewStatus == "UnderReview")), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByClaimNumberAsync_ReturnsHistory()
    {
        var records = new List<ClaimStatusHistory> { new ClaimStatusHistory() };
        var dtos = new List<ClaimStatusHistoryDTO> { new ClaimStatusHistoryDTO() };

        _repoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(records);
        _mapperMock.Setup(m => m.Map<IEnumerable<ClaimStatusHistoryDTO>>(records)).Returns(dtos);

        var result = await _service.GetByClaimNumberAsync("CLM-1");

        result.Should().BeEquivalentTo(dtos);
    }
}
