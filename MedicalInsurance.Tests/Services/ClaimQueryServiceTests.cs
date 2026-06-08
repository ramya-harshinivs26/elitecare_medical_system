using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MedicalInsurance.Tests.Services;

public class ClaimQueryServiceTests
{
    private readonly Mock<IClaimQueryRepository> _queryRepoMock;
    private readonly Mock<IClaimReviewRepository> _reviewRepoMock;
    private readonly Mock<IClaimStatusHistoryService> _historyMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ClaimQueryService>> _loggerMock;
    private readonly ClaimQueryService _service;

    public ClaimQueryServiceTests()
    {
        _queryRepoMock = new Mock<IClaimQueryRepository>();
        _reviewRepoMock = new Mock<IClaimReviewRepository>();
        _historyMock = new Mock<IClaimStatusHistoryService>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ClaimQueryService>>();

        _service = new ClaimQueryService(
            _queryRepoMock.Object,
            _reviewRepoMock.Object,
            _historyMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task RaiseQueryAsync_ShouldThrowNotFound_WhenReviewNotFound()
    {
        var dto = new RaiseClaimQueryDTO { ClaimNumber = "CLM-1" };
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync((ClaimReviewEntity?)null);

        var action = async () => await _service.RaiseQueryAsync(dto);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task RaiseQueryAsync_ShouldAddQueryAndUpdateReview()
    {
        var dto = new RaiseClaimQueryDTO { ClaimNumber = "CLM-1", QueryText = "Need info", RaisedByUserId = "USR-1" };
        var review = new ClaimReviewEntity { ClaimNumber = "CLM-1", ReviewStatus = ClaimReviewStatus.UnderReview };
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(review);

        await _service.RaiseQueryAsync(dto);

        _queryRepoMock.Verify(r => r.AddAsync(It.IsAny<ClaimQueryEntity>()), Times.Once);
        _reviewRepoMock.Verify(r => r.UpdateAsync(It.IsAny<ClaimReviewEntity>()), Times.Once);
        _historyMock.Verify(h => h.AddHistoryAsync("CLM-1", "UnderReview", "QueryRaised", "USR-1", It.IsAny<string>()), Times.Once);
        review.ReviewStatus.Should().Be(ClaimReviewStatus.QueryRaised);
    }

    [Fact]
    public async Task RespondQueryAsync_ShouldThrowNotFound_WhenQueryNotFound()
    {
        var dto = new RespondClaimQueryDTO { ClaimQueryId = 1 };
        _queryRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((ClaimQueryEntity?)null);

        var action = async () => await _service.RespondQueryAsync(dto);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task RespondQueryAsync_ShouldUpdateQueryAndReview()
    {
        var dto = new RespondClaimQueryDTO { ClaimQueryId = 1, ResponseText = "Here is info", RespondedByUserId = "USR-2" };
        var query = new ClaimQueryEntity { ClaimQueryId = 1, ClaimNumber = "CLM-1", Status = "Raised" };
        var review = new ClaimReviewEntity { ClaimNumber = "CLM-1", ReviewStatus = ClaimReviewStatus.QueryRaised };
        
        _queryRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(query);
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(review);

        await _service.RespondQueryAsync(dto);

        _queryRepoMock.Verify(r => r.UpdateAsync(It.IsAny<ClaimQueryEntity>()), Times.Once);
        _reviewRepoMock.Verify(r => r.UpdateAsync(It.IsAny<ClaimReviewEntity>()), Times.Once);
        _historyMock.Verify(h => h.AddHistoryAsync("CLM-1", "QueryRaised", "QueryResponded", "USR-2", It.IsAny<string>()), Times.Once);
        
        query.Status.Should().Be("Responded");
        review.ReviewStatus.Should().Be(ClaimReviewStatus.QueryResponded);
    }

    [Fact]
    public async Task GetByClaimNumberAsync_ShouldReturnQueries()
    {
        var queries = new List<ClaimQueryEntity> { new ClaimQueryEntity { ClaimNumber = "CLM-1" } };
        var dtos = new List<ClaimQueryDTO> { new ClaimQueryDTO { ClaimNumber = "CLM-1" } };
        
        _queryRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(queries);
        _mapperMock.Setup(m => m.Map<IEnumerable<ClaimQueryDTO>>(queries)).Returns(dtos);

        var result = await _service.GetByClaimNumberAsync("CLM-1");

        result.Should().BeEquivalentTo(dtos);
    }
}
