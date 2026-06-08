using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using MedicalInsurance.Infrastructure.Data;

namespace MedicalInsurance.Infrastructure.Repositories;

/// <summary>
/// Repository for claim review operations.
/// </summary>
public class ClaimReviewRepository : IClaimReviewRepository
{
    private readonly MedicalInsuranceDbContext _context;

    /// <summary>
    /// Initializes a new instance of ClaimReviewRepository.
    /// </summary>
    /// <param name="context">Database context.</param>
    public ClaimReviewRepository(
        MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new claim review.
    /// </summary>
    public async Task AddAsync(
        ClaimReviewEntity claimReview)
    {
        await _context.ClaimReviews
            .AddAsync(claimReview);
    }

    /// <summary>
    /// Updates an existing claim review.
    /// </summary>
    public Task UpdateAsync(
        ClaimReviewEntity claimReview)
    {
        _context.ClaimReviews
            .Update(claimReview);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves claim review by id.
    /// </summary>
    public async Task<ClaimReviewEntity?> GetByIdAsync(
        int claimReviewId)
    {
        return await _context.ClaimReviews
            .FirstOrDefaultAsync(x =>
                x.ClaimReviewId ==
                claimReviewId);
    }

    /// <summary>
    /// Retrieves claim review by claim number.
    /// </summary>
    public async Task<ClaimReviewEntity?> GetByClaimNumberAsync(
        string claimNumber)
    {
        return await _context.ClaimReviews
            .FirstOrDefaultAsync(x =>
                x.ClaimNumber == claimNumber);
    }

    /// <summary>
    /// Retrieves reviews assigned to a reviewer.
    /// </summary>
    public async Task<IEnumerable<ClaimReviewEntity>>
        GetByReviewerUserIdAsync(
            string reviewerUserId)
    {
        return await _context.ClaimReviews
            .Where(x =>
                x.ReviewerUserId ==
                reviewerUserId)
            .OrderByDescending(x =>
                x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves reviews by review status.
    /// </summary>
    public async Task<IEnumerable<ClaimReviewEntity>>
        GetByStatusAsync(
            ClaimReviewStatus status)
    {
        return await _context.ClaimReviews
            .Where(x =>
                x.ReviewStatus == status)
            .OrderByDescending(x =>
                x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all claim reviews.
    /// </summary>
    public async Task<IEnumerable<ClaimReviewEntity>>
        GetAllAsync()
    {
        return await _context.ClaimReviews
            .OrderByDescending(x =>
                x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Checks whether claim review exists.
    /// </summary>
    public async Task<bool> ExistsAsync(
        string claimNumber)
    {
        return await _context.ClaimReviews
            .AnyAsync(x =>
                x.ClaimNumber == claimNumber);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}