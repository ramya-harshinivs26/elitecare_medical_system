using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MedicalInsurance.Infrastructure.Data;

namespace MedicalInsurance.Infrastructure.Repositories;

/// <summary>
/// Repository for claim status history operations.
/// </summary>
public class ClaimStatusHistoryRepository
    : IClaimStatusHistoryRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public ClaimStatusHistoryRepository(
        MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds status history record.
    /// </summary>
    public async Task AddAsync(
        ClaimStatusHistory history)
    {
        await _context.ClaimStatusHistories
            .AddAsync(history);
    }

    /// <summary>
    /// Retrieves history record by id.
    /// </summary>
    public async Task<ClaimStatusHistory?> GetByIdAsync(
        int claimStatusHistoryId)
    {
        return await _context.ClaimStatusHistories
            .FirstOrDefaultAsync(x =>
                x.ClaimStatusHistoryId ==
                claimStatusHistoryId);
    }

    /// <summary>
    /// Retrieves all status changes for claim.
    /// </summary>
    public async Task<IEnumerable<ClaimStatusHistory>>
        GetByClaimNumberAsync(string claimNumber)
    {
        return await _context.ClaimStatusHistories
            .Where(x => x.ClaimNumber == claimNumber)
            .OrderBy(x => x.ChangedDate)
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