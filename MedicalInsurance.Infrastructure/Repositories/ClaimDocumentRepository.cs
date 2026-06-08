using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Infrastructure.Repositories;

public class ClaimDocumentRepository
    : IClaimDocumentRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public ClaimDocumentRepository(
        MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        ClaimDocument document,
        CancellationToken cancellationToken)
    {
        await _context.ClaimDocuments
            .AddAsync(document, cancellationToken);
    }

    public async Task<IReadOnlyList<ClaimDocument>>
        GetByClaimNumberAsync(
            string claimNumber,
            CancellationToken cancellationToken)
    {
        return await _context.ClaimDocuments
            .Where(x => x.ClaimNumber == claimNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<ClaimDocument?>
        GetByIdAsync(
    int claimDocumentId,
    CancellationToken cancellationToken)
    {
        return await _context.ClaimDocuments
            .FirstOrDefaultAsync(
                x => x.ClaimDocumentId == claimDocumentId,
                cancellationToken);
    } 


    public Task DeleteAsync(
    ClaimDocument document,
    CancellationToken cancellationToken)
    {
        _context.ClaimDocuments.Remove(document);

        return Task.CompletedTask;
    } 

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(
            cancellationToken);
    }


}