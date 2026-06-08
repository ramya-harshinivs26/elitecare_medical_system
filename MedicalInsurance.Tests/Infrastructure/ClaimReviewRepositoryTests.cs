using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Tests.Infrastructure;

public class ClaimReviewRepositoryTests : IDisposable
{
    private readonly MedicalInsuranceDbContext _context;
    private readonly ClaimReviewRepository _repository;

    public ClaimReviewRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        _context = new MedicalInsuranceDbContext(options);
        _repository = new ClaimReviewRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddReview()
    {
        var review = new ClaimReviewEntity
        {
            ClaimNumber = "CLM-1",
            ReviewerUserId = "USR-1",
            ReviewStatus = ClaimReviewStatus.Assigned
        };

        await _repository.AddAsync(review);
        await _repository.SaveChangesAsync();

        var result = await _context.ClaimReviews.FirstOrDefaultAsync(c => c.ClaimNumber == "CLM-1");
        result.Should().NotBeNull();
        result!.ReviewerUserId.Should().Be("USR-1");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateReview()
    {
        var review = new ClaimReviewEntity { ClaimNumber = "CLM-2", ReviewStatus = ClaimReviewStatus.Assigned };
        await _context.ClaimReviews.AddAsync(review);
        await _context.SaveChangesAsync();

        review.ReviewStatus = ClaimReviewStatus.UnderReview;
        await _repository.UpdateAsync(review);
        await _repository.SaveChangesAsync();

        var updated = await _context.ClaimReviews.FirstOrDefaultAsync(c => c.ClaimNumber == "CLM-2");
        updated!.ReviewStatus.Should().Be(ClaimReviewStatus.UnderReview);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnReview()
    {
        var review = new ClaimReviewEntity { ClaimReviewId = 5, ClaimNumber = "CLM-3" };
        await _context.ClaimReviews.AddAsync(review);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(5);

        result.Should().NotBeNull();
        result!.ClaimNumber.Should().Be("CLM-3");
    }

    [Fact]
    public async Task GetByClaimNumberAsync_ShouldReturnReview()
    {
        var review = new ClaimReviewEntity { ClaimNumber = "CLM-4" };
        await _context.ClaimReviews.AddAsync(review);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByClaimNumberAsync("CLM-4");

        result.Should().NotBeNull();
        result!.ClaimNumber.Should().Be("CLM-4");
    }

    [Fact]
    public async Task GetByReviewerUserIdAsync_ShouldReturnReviews()
    {
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-5", ReviewerUserId = "USR-A" });
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-6", ReviewerUserId = "USR-A" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByReviewerUserIdAsync("USR-A");

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnReviews()
    {
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-7", ReviewStatus = ClaimReviewStatus.Assigned });
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-8", ReviewStatus = ClaimReviewStatus.UnderReview });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByStatusAsync(ClaimReviewStatus.Assigned);

        result.Should().HaveCount(1);
        result.First().ClaimNumber.Should().Be("CLM-7");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAll()
    {
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-9" });
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-10" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenExists()
    {
        await _context.ClaimReviews.AddAsync(new ClaimReviewEntity { ClaimNumber = "CLM-11" });
        await _context.SaveChangesAsync();

        var result = await _repository.ExistsAsync("CLM-11");
        var resultFalse = await _repository.ExistsAsync("CLM-12");

        result.Should().BeTrue();
        resultFalse.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
