using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class ClaimReviewServiceTests
{
    private readonly Mock<IClaimReviewRepository> _reviewRepoMock;
    private readonly Mock<IClaimRepository> _claimRepoMock;
    private readonly Mock<IPolicyRepository> _policyRepoMock;
    private readonly Mock<IClaimStatusHistoryService> _historyMock;
    private readonly Mock<ILogger<ClaimReviewService>> _loggerMock;
    private readonly ClaimReviewService _service;

    public ClaimReviewServiceTests()
    {
        _reviewRepoMock = new Mock<IClaimReviewRepository>();
        _claimRepoMock = new Mock<IClaimRepository>();
        _policyRepoMock = new Mock<IPolicyRepository>();
        _historyMock = new Mock<IClaimStatusHistoryService>();
        _loggerMock = new Mock<ILogger<ClaimReviewService>>();

        _service = new ClaimReviewService(
            _claimRepoMock.Object,
            _policyRepoMock.Object,
            _reviewRepoMock.Object,
            _historyMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task AssignClaimAsync_ThrowsNotFound_WhenClaimNotFound()
    {
        var dto = new AssignClaimReviewDTO { ClaimNumber = "CLM-1" };
        _claimRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1", It.IsAny<CancellationToken>())).ReturnsAsync((ClaimEntity?)null);

        var action = async () => await _service.AssignClaimAsync(dto);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task AssignClaimAsync_ThrowsBusinessException_WhenAlreadyAssigned()
    {
        var dto = new AssignClaimReviewDTO { ClaimNumber = "CLM-1" };
        var claim = new ClaimEntity { ClaimNumber = "CLM-1" };
        _claimRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1", It.IsAny<CancellationToken>())).ReturnsAsync(claim);
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(new ClaimReviewEntity());

        var action = async () => await _service.AssignClaimAsync(dto);

        await action.Should().ThrowAsync<BusinessException>().WithMessage("Claim is already assigned for review.");
    }

    [Fact]
    public async Task StartReviewAsync_ThrowsNotFound_WhenReviewNotFound()
    {
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync((ClaimReviewEntity?)null);

        var action = async () => await _service.StartReviewAsync("CLM-1");

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task RecommendApprovalAsync_ThrowsNotFound_WhenReviewNotFound()
    {
        var dto = new ApproveClaimDTO { ClaimNumber = "CLM-1" };
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync((ClaimReviewEntity?)null);

        var action = async () => await _service.RecommendApprovalAsync(dto);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task RecommendPartialApprovalAsync_ThrowsBusinessException_WhenAmountTooHigh()
    {
        var dto = new PartialApproveClaimDTO { ClaimNumber = "CLM-1", ApprovedAmount = 200, RequestedAmount = 200 };
        var review = new ClaimReviewEntity();
        var claim = new ClaimEntity { PolicyNumber = "POL-1" };
        var policy = new CustomerPolicyEntity { RemainingCoverageAmount = 100 };
        
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(review);
        _claimRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1", It.IsAny<CancellationToken>())).ReturnsAsync(claim);
        _policyRepoMock.Setup(r => r.GetByPolicyNumberAsync("POL-1", It.IsAny<CancellationToken>())).ReturnsAsync(policy);

        var action = async () => await _service.RecommendPartialApprovalAsync(dto);

        await action.Should().ThrowAsync<BusinessException>().WithMessage("Approved amount cannot exceed available coverage.");
    }

    [Fact]
    public async Task RecommendRejectionAsync_ThrowsNotFound_WhenReviewNotFound()
    {
        var dto = new RejectClaimDTO { ClaimNumber = "CLM-1" };
        _reviewRepoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync((ClaimReviewEntity?)null);

        var action = async () => await _service.RecommendRejectionAsync(dto);

        await action.Should().ThrowAsync<NotFoundException>();
    }
}
