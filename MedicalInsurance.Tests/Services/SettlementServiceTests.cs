using FluentAssertions;
using MedicalInsurance.Application.DTOs.Settlement;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsuranceClaim.Domain.Enums;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace MedicalInsurance.Tests.Services;

/// <summary>
/// Unit tests for <see cref="SettlementService"/> using Moq and FluentAssertions.
/// </summary>
public class SettlementServiceTests
{
    private readonly Mock<ISettlementRepository> _repositoryMock;
    private readonly SettlementService _service;

    public SettlementServiceTests()
    {
        _repositoryMock = new Mock<ISettlementRepository>();
        _service = new SettlementService(_repositoryMock.Object);
    }

    /// <summary>
    /// Tests that ProcessSettlementAsync returns success when a valid approved claim is processed.
    /// </summary>
    [Fact]
    public async Task ProcessSettlementAsync_ValidApprovedClaim_ReturnsSuccess()
    {
        // Arrange
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-123",
            ClaimStatus = ClaimStatus.Approved,
            ClaimAmount = 5000m,
            PolicyNumber = "POL-001"
        };

        _repositoryMock
            .Setup(r => r.GetClaimForSettlementAsync("CLM-123"))
            .ReturnsAsync(claim);

        _repositoryMock
            .Setup(r => r.CreateSettlementAsync(It.IsAny<SettlementEntity>()))
            .ReturnsAsync((SettlementEntity s) => s);

        var dto = new ProcessSettlementDTO
        {
            ClaimNumber = "CLM-123",
            SettlementAmount = 5000m,
            Remarks = "All good"
        };

        // Act
        var result = await _service.ProcessSettlementAsync(dto, "Admin");

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.SettlementAmount.Should().Be(5000m);
        result.Data.SettlementStatus.Should().Be(SettlementStatus.Processed.ToString());
        claim.ClaimStatus.Should().Be(ClaimStatus.Settled);
    }

    /// <summary>
    /// Tests that ProcessSettlementAsync returns an error when the claim is not found.
    /// </summary>
    [Fact]
    public async Task ProcessSettlementAsync_ClaimNotFound_ReturnsError()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetClaimForSettlementAsync("CLM-404"))
            .ReturnsAsync((ClaimEntity?)null);

        var dto = new ProcessSettlementDTO
        {
            ClaimNumber = "CLM-404",
            SettlementAmount = 5000m
        };

        // Act
        var result = await _service.ProcessSettlementAsync(dto, "Admin");

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Claim not found");
    }

    /// <summary>
    /// Tests that ProcessSettlementAsync returns an error when the claim is not in Approved status.
    /// </summary>
    [Fact]
    public async Task ProcessSettlementAsync_ClaimNotApproved_ReturnsError()
    {
        // Arrange
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-456",
            ClaimStatus = ClaimStatus.Submitted,
            ClaimAmount = 5000m
        };

        _repositoryMock
            .Setup(r => r.GetClaimForSettlementAsync("CLM-456"))
            .ReturnsAsync(claim);

        var dto = new ProcessSettlementDTO
        {
            ClaimNumber = "CLM-456",
            SettlementAmount = 5000m
        };

        // Act
        var result = await _service.ProcessSettlementAsync(dto, "Admin");

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Only approved claims can be settled");
    }

    /// <summary>
    /// Tests that ProcessSettlementAsync returns an error when the settlement amount exceeds the claim amount.
    /// </summary>
    [Fact]
    public async Task ProcessSettlementAsync_SettlementAmountExceedsClaim_ReturnsError()
    {
        // Arrange
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-789",
            ClaimStatus = ClaimStatus.Approved,
            ClaimAmount = 5000m
        };

        _repositoryMock
            .Setup(r => r.GetClaimForSettlementAsync("CLM-789"))
            .ReturnsAsync(claim);

        var dto = new ProcessSettlementDTO
        {
            ClaimNumber = "CLM-789",
            SettlementAmount = 6000m // Exceeds 5000
        };

        // Act
        var result = await _service.ProcessSettlementAsync(dto, "Admin");

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Settlement amount cannot exceed the approved claim amount");
    }

    /// <summary>
    /// Tests that ProcessSettlementAsync returns an error when the settlement amount exceeds the remaining coverage.
    /// </summary>
    [Fact]
    public async Task ProcessSettlementAsync_SettlementAmountExceedsCoverage_ReturnsError()
    {
        // Arrange
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-800",
            ClaimStatus = ClaimStatus.Approved,
            ClaimAmount = 5000m,
            CustomerPolicy = new CustomerPolicyEntity
            {
                RemainingCoverageAmount = 4000m // Less than settlement amount
            }
        };

        _repositoryMock
            .Setup(r => r.GetClaimForSettlementAsync("CLM-800"))
            .ReturnsAsync(claim);

        var dto = new ProcessSettlementDTO
        {
            ClaimNumber = "CLM-800",
            SettlementAmount = 5000m
        };

        // Act
        var result = await _service.ProcessSettlementAsync(dto, "Admin");

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Settlement amount cannot exceed the remaining policy coverage");
    }

    /// <summary>
    /// Tests that ProcessSettlementAsync returns an error if a settlement has already been processed.
    /// </summary>
    [Fact]
    public async Task ProcessSettlementAsync_AlreadySettled_ReturnsError()
    {
        // Arrange
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-999",
            ClaimStatus = ClaimStatus.Approved,
            ClaimAmount = 5000m,
            Settlement = new SettlementEntity
            {
                SettlementNumber = "SET-001"
            }
        };

        _repositoryMock
            .Setup(r => r.GetClaimForSettlementAsync("CLM-999"))
            .ReturnsAsync(claim);

        var dto = new ProcessSettlementDTO
        {
            ClaimNumber = "CLM-999",
            SettlementAmount = 5000m
        };

        // Act
        var result = await _service.ProcessSettlementAsync(dto, "Admin");

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Settlement has already been processed");
    }

    /// <summary>
    /// Tests that GetSettlementByClaimIdAsync returns the settlement if it exists.
    /// </summary>
    [Fact]
    public async Task GetSettlementByClaimIdAsync_WhenFound_ReturnsSettlement()
    {
        // Arrange
        var settlement = new SettlementEntity
        {
            SettlementNumber = "SET-123",
            ClaimNumber = "CLM-123",
            SettlementAmount = 5000m,
            SettlementStatus = SettlementStatus.Processed
        };

        _repositoryMock
            .Setup(r => r.GetSettlementByClaimNumberAsync("CLM-123"))
            .ReturnsAsync(settlement);

        // Act
        var result = await _service.GetSettlementByClaimIdAsync("CLM-123");

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.SettlementNumber.Should().Be("SET-123");
    }

    /// <summary>
    /// Tests that GetSettlementByClaimIdAsync returns an error if not found.
    /// </summary>
    [Fact]
    public async Task GetSettlementByClaimIdAsync_WhenNotFound_ReturnsError()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetSettlementByClaimNumberAsync("CLM-404"))
            .ReturnsAsync((SettlementEntity?)null);

        // Act
        var result = await _service.GetSettlementByClaimIdAsync("CLM-404");

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Settlement not found");
    }
}
