using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace MedicalInsurance.Tests.Infrastructure;

public class ClaimRepositoryTests : IDisposable
{
    private readonly MedicalInsuranceDbContext _context;
    private readonly ClaimRepository _repository;

    public ClaimRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        _context = new MedicalInsuranceDbContext(options);
        var loggerMock = new Mock<ILogger<ClaimRepository>>();
        _repository = new ClaimRepository(_context, loggerMock.Object);
    }

    [Fact]
    public async Task AddAsync_ShouldAddClaim()
    {
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-123",
            PolicyNumber = "POL-123",
            InsureeNumber = "INS-123"
        };

        await _repository.AddAsync(claim, CancellationToken.None);

        var result = await _context.Claims.FirstOrDefaultAsync(c => c.ClaimNumber == "CLM-123");
        result.Should().NotBeNull();
        result!.PolicyNumber.Should().Be("POL-123");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateClaim()
    {
        var claim = new ClaimEntity
        {
            ClaimNumber = "CLM-124",
            PolicyNumber = "POL-123",
            InsureeNumber = "INS-123",
            ClaimStatus = MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Submitted
        };
        await _context.Claims.AddAsync(claim);
        await _context.SaveChangesAsync();

        claim.ClaimStatus = MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved;
        await _repository.UpdateAsync(claim, CancellationToken.None);

        var updated = await _context.Claims.FirstOrDefaultAsync(c => c.ClaimNumber == "CLM-124");
        updated!.ClaimStatus.Should().Be(MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved);
    }

    [Fact]
    public async Task GetByClaimNumberAsync_ShouldReturnClaim()
    {
        var claim = new ClaimEntity { ClaimNumber = "CLM-125", PolicyNumber = "POL-125" };
        await _context.Claims.AddAsync(claim);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByClaimNumberAsync("CLM-125", CancellationToken.None);

        result.Should().NotBeNull();
        result!.PolicyNumber.Should().Be("POL-125");
    }

    [Fact]
    public async Task GetByPolicyNumberAsync_ShouldReturnClaims()
    {
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-126", PolicyNumber = "POL-126" });
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-127", PolicyNumber = "POL-126" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByPolicyNumberAsync("POL-126", CancellationToken.None);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByInsureeNumberAsync_ShouldReturnClaims()
    {
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-128", InsureeNumber = "INS-128" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByInsureeNumberAsync("INS-128", CancellationToken.None);

        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetPendingClaimsAsync_ShouldReturnSubmittedOrUnderReview()
    {
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-129", ClaimStatus = MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Submitted });
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-130", ClaimStatus = MedicalInsuranceClaim.Domain.Enums.ClaimStatus.UnderReview });
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-131", ClaimStatus = MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved });
        await _context.SaveChangesAsync();

        var result = await _repository.GetPendingClaimsAsync(CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().Contain(c => c.ClaimNumber == "CLM-129");
        result.Should().Contain(c => c.ClaimNumber == "CLM-130");
    }

    [Fact]
    public async Task GetLatestClaimAsync_ShouldReturnMostRecent()
    {
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-OLD", CreatedDate = DateTime.UtcNow.AddDays(-2) });
        await _context.Claims.AddAsync(new ClaimEntity { ClaimNumber = "CLM-NEW", CreatedDate = DateTime.UtcNow });
        await _context.SaveChangesAsync();

        var result = await _repository.GetLatestClaimAsync(CancellationToken.None);

        result.Should().NotBeNull();
        result!.ClaimNumber.Should().Be("CLM-NEW");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
