using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;

namespace MedicalInsurance.Application.Interfaces;

public interface IDocumentVerificationService
{
    Task VerifyDocumentAsync(
        DocumentVerificationDTO dto, CancellationToken cancellationToken);

    Task<DocumentVerificationDTO?>
        GetByClaimDocumentIdAsync(
            int claimDocumentId);

    Task<IEnumerable<DocumentVerificationDTO>>
    GetByClaimNumberAsync(
        string claimNumber);
}