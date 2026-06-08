using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces.Repositories;

public interface IClaimDocumentRepository
{
    Task AddAsync(
        ClaimDocument document,
        CancellationToken cancellationToken);

    Task<ClaimDocument?> GetByIdAsync(
        int ClaimDocumentId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ClaimDocument>>
        GetByClaimNumberAsync(
            string claimNumber,
            CancellationToken cancellationToken);

    Task DeleteAsync(
       ClaimDocument document,
       CancellationToken cancellationToken); 


    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}