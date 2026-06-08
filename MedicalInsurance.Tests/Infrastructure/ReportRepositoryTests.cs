using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsuranceClaim.Domain.Enums;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;

namespace MedicalInsurance.Tests.Infrastructure;

public class ReportRepositoryTests : IDisposable
{
    private readonly MedicalInsuranceDbContext _context;
    private readonly ReportRepository _repository;

    public ReportRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new MedicalInsuranceDbContext(options);
        _repository = new ReportRepository(_context);
    }

    [Fact]
    public async Task GetDashboardMetricsAsync_ShouldCalculatePartiallyApprovedCorrectly()
    {
        // Arrange
        var claim1 = new ClaimEntity
        {
            ClaimNumber = "CLM-001",
            ClaimStatus = ClaimStatus.Approved,
            ClaimAmount = 1000m,
            SubmissionDate = DateTime.UtcNow
        };
        
        var claimReview1 = new ClaimReviewEntity
        {
            ClaimNumber = "CLM-001",
            ApprovedAmount = 1000m
        };

        var claim2 = new ClaimEntity
        {
            ClaimNumber = "CLM-002",
            ClaimStatus = ClaimStatus.PartiallyApproved,
            ClaimAmount = 2000m,
            SubmissionDate = DateTime.UtcNow
        };

        var claimReview2 = new ClaimReviewEntity
        {
            ClaimNumber = "CLM-002",
            ApprovedAmount = 1200m
        };

        var claim3 = new ClaimEntity
        {
            ClaimNumber = "CLM-003",
            ClaimStatus = ClaimStatus.Rejected,
            ClaimAmount = 500m,
            SubmissionDate = DateTime.UtcNow
        };

        _context.Claims.AddRange(claim1, claim2, claim3);
        _context.ClaimReviews.AddRange(claimReview1, claimReview2);
        await _context.SaveChangesAsync();

        // Act
        var metrics = await _repository.GetDashboardMetricsAsync();

        // Assert
        metrics.Should().NotBeNull();
        metrics.TotalClaimsSubmitted.Should().Be(3);
        metrics.TotalApprovedAmount.Should().Be(1000m); // Only approved claims amount
        metrics.TotalPartiallyApprovedAmount.Should().Be(1200m); // Only partially approved amount
        metrics.TotalClaimsPartiallyApproved.Should().Be(1);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
