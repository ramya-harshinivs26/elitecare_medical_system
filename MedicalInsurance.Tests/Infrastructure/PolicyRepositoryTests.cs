using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using MedicalInsuranceClaim.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Tests.Infrastructure;

/// <summary>
/// Integration tests for <see cref="PolicyRepository"/> using EF Core InMemory database.
/// Validates CRUD and query operations for customer policies and related entities.
/// </summary>
public class PolicyRepositoryTests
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
    /// Tests that <see cref="PolicyRepository.AddAsync"/> persists a policy to the database.
    /// </summary>
    [Fact]
    public async Task AddAsync_ShouldPersistPolicy()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new PolicyRepository(context);
        var policy = new CustomerPolicyEntity
        {
            PolicyNumber = "POL-TEST-001",
            InsureeNumber = "INS-2026-000001",
            CoverageAmount = 500000,
            RemainingCoverageAmount = 500000,
            PolicyStatus = MedicalInsurance.Domain.Enums.PolicyStatus.Active,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        // Act
        await repo.AddAsync(policy, CancellationToken.None);

        // Assert
        var saved = await context.CustomerPolicies.FirstOrDefaultAsync(x => x.PolicyNumber == "POL-TEST-001");
        saved.Should().NotBeNull();
        saved!.InsureeNumber.Should().Be("INS-2026-000001");
    }

    /// <summary>
    /// Tests that <see cref="PolicyRepository.GetByPolicyNumberAsync"/> returns the correct policy when it exists.
    /// </summary>
    [Fact]
    public async Task GetByPolicyNumberAsync_WhenExists_ReturnsPolicy()
    {
        // Arrange
        await using var context = CreateContext();
        var policy = new CustomerPolicyEntity
        {
            PolicyNumber = "POL-FIND-001",
            InsureeNumber = "INS-2026-000002",
            CoverageAmount = 300000,
            RemainingCoverageAmount = 300000,
            CreatedDate = DateTime.UtcNow,
            IsActive = true,
            Insuree = new InsureeEntity { InsureeNumber = "INS-2026-000002" },
            PolicyPlan = new PolicyPlanEntity { PolicyPlanId = "PLAN-1" }
        };
        context.CustomerPolicies.Add(policy);
        await context.SaveChangesAsync();

        var repo = new PolicyRepository(context);

        // Act
        var result = await repo.GetByPolicyNumberAsync("POL-FIND-001", CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.PolicyNumber.Should().Be("POL-FIND-001");
    }

    /// <summary>
    /// Tests that <see cref="PolicyRepository.GetByPolicyNumberAsync"/> returns null when the policy does not exist.
    /// </summary>
    [Fact]
    public async Task GetByPolicyNumberAsync_WhenNotExists_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new PolicyRepository(context);

        // Act
        var result = await repo.GetByPolicyNumberAsync("POL-NONEXISTENT", CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that <see cref="PolicyRepository.GetPoliciesByInsureeAsync"/> returns all policies belonging to a specific insuree.
    /// </summary>
    [Fact]
    public async Task GetPoliciesByInsureeAsync_ReturnsPoliciesForInsuree()
    {
        // Arrange
        await using var context = CreateContext();
        var insuree = new InsureeEntity { InsureeNumber = "INS-2026-000003" };
        var plan = new PolicyPlanEntity { PolicyPlanId = "PLAN-1" };
        context.CustomerPolicies.AddRange(
            new CustomerPolicyEntity
            {
                PolicyNumber = "POL-INS-001",
                InsureeNumber = "INS-2026-000003",
                CoverageAmount = 100000,
                RemainingCoverageAmount = 100000,
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                Insuree = insuree,
                PolicyPlan = plan
            },
            new CustomerPolicyEntity
            {
                PolicyNumber = "POL-INS-002",
                InsureeNumber = "INS-2026-000003",
                CoverageAmount = 200000,
                RemainingCoverageAmount = 200000,
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                Insuree = insuree,
                PolicyPlan = plan
            },
            new CustomerPolicyEntity
            {
                PolicyNumber = "POL-OTHER-001",
                InsureeNumber = "INS-2026-000099",
                CoverageAmount = 50000,
                RemainingCoverageAmount = 50000,
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                Insuree = new InsureeEntity { InsureeNumber = "INS-2026-000099" },
                PolicyPlan = plan
            });
        await context.SaveChangesAsync();

        var repo = new PolicyRepository(context);

        // Act
        var result = await repo.GetPoliciesByInsureeAsync("INS-2026-000003", CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(p => p.InsureeNumber.Should().Be("INS-2026-000003"));
    }

    /// <summary>
    /// Tests that <see cref="PolicyRepository.GetInsureeAsync"/> returns the correct insuree when found.
    /// </summary>
    [Fact]
    public async Task GetInsureeAsync_WhenExists_ReturnsInsuree()
    {
        // Arrange
        await using var context = CreateContext();
        var insuree = new InsureeEntity
        {
            InsureeNumber = "INS-FIND-001",
            FirstName = "Test",
            LastName = "User",
            Email = "test@test.com",
            PhoneNumber = "9999999999",
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
        context.Insurees.Add(insuree);
        await context.SaveChangesAsync();

        var repo = new PolicyRepository(context);

        // Act
        var result = await repo.GetInsureeAsync("INS-FIND-001", CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.InsureeNumber.Should().Be("INS-FIND-001");
    }

    /// <summary>
    /// Tests that <see cref="PolicyRepository.GetInsureeAsync"/> returns null when the insuree does not exist.
    /// </summary>
    [Fact]
    public async Task GetInsureeAsync_WhenNotExists_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new PolicyRepository(context);

        // Act
        var result = await repo.GetInsureeAsync("INS-NONEXISTENT", CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
