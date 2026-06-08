using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MedicalInsurance.Infrastructure.Data;
namespace MedicalInsurance.Infrastructure.Repositories;

/// <summary>
/// Repository for document verification operations.
/// </summary>
public class DocumentVerificationRepository
    : IDocumentVerificationRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public DocumentVerificationRepository(
        MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds verification record.
    /// </summary>
    public async Task AddAsync(
        DocumentVerificationEntity verification)
    {
        await _context.DocumentVerifications
            .AddAsync(verification);
    }

    /// <summary>
    /// Updates verification record.
    /// </summary>
    public Task UpdateAsync(
        DocumentVerificationEntity verification)
    {
        _context.DocumentVerifications
            .Update(verification);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves verification by identifier.
    /// </summary>
    public async Task<DocumentVerificationEntity?> GetByIdAsync(
        int documentVerificationId)
    {
        return await _context.DocumentVerifications
            .FirstOrDefaultAsync(x =>
                x.DocumentVerificationId ==
                documentVerificationId);
    }

    /// <summary>
    /// Retrieves verifications by claim document id.
    /// </summary>
    public async Task<DocumentVerificationEntity?>
     GetByClaimDocumentIdAsync(
         int claimDocumentId)
    {
        return await _context.DocumentVerifications
            .FirstOrDefaultAsync(
                x => x.ClaimDocumentId ==
                     claimDocumentId);
    }

    /// <summary>
    /// Retrieves all document verifications for a claim.
    /// </summary>
    public async Task<IEnumerable<DocumentVerificationEntity>>
        GetByClaimNumberAsync(string claimNumber)
    {
        return await _context.DocumentVerifications
            .Include(x => x.ClaimDocument)
            .Where(x => x.ClaimDocument.ClaimNumber ==
                        claimNumber)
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