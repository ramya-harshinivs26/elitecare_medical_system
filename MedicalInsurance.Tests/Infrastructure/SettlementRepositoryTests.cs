using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using MedicalInsuranceClaim.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Tests.Infrastructure;

/// <summary>
/// Integration tests for <see cref="SettlementRepository"/> using EF Core InMemory database.
/// Validates settlement creation and retrieval operations.
/// </summary>
public class SettlementRepositoryTests
{
    /// <summary>
    /// Creates a new <see cref="MedicalInsuranceDbContext"/> backed by an isolated InMemory database.
    /// </summary>
    private static MedicalInsuranceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new MedicalInsuranceDbContext(options);
    }

    /// <summary>
    /// Tests that <see cref="SettlementRepository.GetClaimForSettlementAsync"/> 
    /// returns the claim with its navigation properties when found.
    /// </summary>
    [Fact]
    public async Task GetClaimForSettlementAsync_WhenClaimExists_ReturnsClaimWithNavigations()
    {
        // Arrange
        await using var context = CreateContext();
        var policy = new CustomerPolicyEntity { PolicyNumber = "POL-TEST-001" };
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-2026-000001",
            PolicyNumber = "POL-TEST-001",
            InsureeNumber = "INS-TEST-001",
            ClaimStatus = ClaimStatus.Approved,
            ClaimAmount = 50000,
            CreatedDate = DateTime.UtcNow,
            IsActive = true,
            CustomerPolicy = policy
        };
        context.CustomerPolicies.Add(policy);
        context.Claims.Add(claim);
        await context.SaveChangesAsync();

        var repo = new SettlementRepository(context);

        // Act
        var result = await repo.GetClaimForSettlementAsync("CLM-2026-000001");

        // Assert
        result.Should().NotBeNull();
        result!.ClaimNumber.Should().Be("CLM-2026-000001");
    }

    /// <summary>
    /// Tests that <see cref="SettlementRepository.GetClaimForSettlementAsync"/> 
    /// returns null when the claim does not exist.
    /// </summary>
    [Fact]
    public async Task GetClaimForSettlementAsync_WhenClaimNotFound_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new SettlementRepository(context);

        // Act
        var result = await repo.GetClaimForSettlementAsync("CLM-NONEXISTENT");

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that <see cref="SettlementRepository.CreateSettlementAsync"/> 
    /// persists the settlement entity and returns it with an ID.
    /// </summary>
    [Fact]
    public async Task CreateSettlementAsync_ShouldPersistSettlement()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new SettlementRepository(context);

        var settlement = new SettlementEntity
        {
            SettlementNumber = "SET-20260603123456-123",
            ClaimNumber = "CLM-2026-000001",
            PolicyNumber = "POL-TEST-001",
            SettlementAmount = 45000,
            SettlementDate = DateTime.UtcNow,
            SettlementStatus = MedicalInsurance.Domain.Enums.SettlementStatus.Processed,
            TransactionReference = "TRX-ABCD1234",
            CreatedDate = DateTime.UtcNow
        };

        // Act
        var result = await repo.CreateSettlementAsync(settlement);

        // Assert
        result.Should().NotBeNull();
        result.SettlementNumber.Should().Be("SET-20260603123456-123");

        var saved = await context.Settlements.FirstOrDefaultAsync(s => s.ClaimNumber == "CLM-2026-000001");
        saved.Should().NotBeNull();
    }

    /// <summary>
    /// Tests that <see cref="SettlementRepository.GetSettlementByClaimNumberAsync"/> 
    /// returns the settlement when it exists.
    /// </summary>
    [Fact]
    public async Task GetSettlementByClaimNumberAsync_WhenExists_ReturnsSettlement()
    {
        // Arrange
        await using var context = CreateContext();
        var settlement = new SettlementEntity
        {
            SettlementNumber = "SET-FIND-001",
            ClaimNumber = "CLM-FIND-001",
            PolicyNumber = "POL-FIND-001",
            SettlementAmount = 10000,
            SettlementDate = DateTime.UtcNow,
            SettlementStatus = MedicalInsurance.Domain.Enums.SettlementStatus.Processed,
            TransactionReference = "TRX-FIND001",
            CreatedDate = DateTime.UtcNow
        };
        context.Settlements.Add(settlement);
        await context.SaveChangesAsync();

        var repo = new SettlementRepository(context);

        // Act
        var result = await repo.GetSettlementByClaimNumberAsync("CLM-FIND-001");

        // Assert
        result.Should().NotBeNull();
        result!.SettlementNumber.Should().Be("SET-FIND-001");
    }

    /// <summary>
    /// Tests that <see cref="SettlementRepository.GetSettlementByClaimNumberAsync"/> 
    /// returns null when no settlement exists for the given claim number.
    /// </summary>
    [Fact]
    public async Task GetSettlementByClaimNumberAsync_WhenNotExists_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new SettlementRepository(context);

        // Act
        var result = await repo.GetSettlementByClaimNumberAsync("CLM-NONEXISTENT");

        // Assert
        result.Should().BeNull();
    }
}
