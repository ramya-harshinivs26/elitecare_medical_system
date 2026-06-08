using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces;

public interface IDocumentVerificationRepository
{
    Task AddAsync(
        DocumentVerificationEntity verification);

    Task UpdateAsync(
        DocumentVerificationEntity verification);

    Task<DocumentVerificationEntity?>
        GetByClaimDocumentIdAsync(
            int claimDocumentId);


    Task<IEnumerable<DocumentVerificationEntity>>
        GetByClaimNumberAsync(
            string claimNumber);

    Task<int> SaveChangesAsync();
}