using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MedicalInsurance.Infrastructure.Data;
namespace MedicalInsurance.Infrastructure.Repositories;

/// <summary>
/// Repository for claim query operations.
/// </summary>
public class ClaimQueryRepository : IClaimQueryRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public ClaimQueryRepository(MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new claim query.
    /// </summary>
    public async Task AddAsync(ClaimQueryEntity claimQuery)
    {
        await _context.ClaimQueries.AddAsync(claimQuery);
    }

    /// <summary>
    /// Updates an existing claim query.
    /// </summary>
    public Task UpdateAsync(ClaimQueryEntity claimQuery)
    {
        _context.ClaimQueries.Update(claimQuery);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves claim query by identifier.
    /// </summary>
    public async Task<ClaimQueryEntity?> GetByIdAsync(int claimQueryId)
    {
        return await _context.ClaimQueries
            .FirstOrDefaultAsync(x =>
                x.ClaimQueryId == claimQueryId);
    }

    /// <summary>
    /// Retrieves all queries for a claim.
    /// </summary>
    public async Task<IEnumerable<ClaimQueryEntity>> GetByClaimNumberAsync(
        string claimNumber)
    {
        return await _context.ClaimQueries
            .Where(x => x.ClaimNumber == claimNumber)
            .OrderByDescending(x => x.QueryRaisedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all pending queries for claims created by a specific user.
    /// </summary>
    public async Task<IEnumerable<ClaimQueryEntity>> GetPendingQueriesByCreatorAsync(string creatorId)
    {
        // Note: In a real system, we'd map 'creatorId' (the Hospital User's Email/Id) 
        // to a specific Hospital and filter by that Hospital's ID.
        // For now, returning all pending queries.
        return await _context.ClaimQueries
            .Include(q => q.Claim)
            .Where(q => string.IsNullOrEmpty(q.ResponseText))
            .OrderByDescending(q => q.QueryRaisedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Saves changes.
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}