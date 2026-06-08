using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces.Repositories
{
    public interface IClaimRepository
    {
        Task AddAsync(
            ClaimEntity claim,
            CancellationToken cancellationToken);

        Task UpdateAsync(
            ClaimEntity claim,
            CancellationToken cancellationToken);

        Task<ClaimEntity?> GetByClaimNumberAsync(
            string claimNumber,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ClaimEntity>>
            GetByPolicyNumberAsync(
                string policyNumber,
                CancellationToken cancellationToken);

        Task<IReadOnlyList<ClaimEntity>> GetByInsureeNumberAsync(
            string insureeNumber,
            CancellationToken cancellationToken);

        Task<ClaimEntity?> GetLatestClaimAsync(
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ClaimEntity>> GetPendingClaimsAsync(
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ClaimEntity>> GetClaimsByCreatorAsync(
            string createdBy,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ClaimEntity>> GetClaimsByHospitalAsync(
            string hospitalCode,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ClaimEntity>> GetApprovedClaimsAsync(
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}

