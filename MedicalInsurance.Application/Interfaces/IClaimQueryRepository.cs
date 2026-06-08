using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces.Repositories;

public interface IClaimQueryRepository
{
    Task AddAsync(ClaimQueryEntity claimQuery);

    Task UpdateAsync(ClaimQueryEntity claimQuery);

    Task<ClaimQueryEntity?> GetByIdAsync(int claimQueryId);

    Task<IEnumerable<ClaimQueryEntity>> GetByClaimNumberAsync(string claimNumber);

    Task<IEnumerable<ClaimQueryEntity>> GetPendingQueriesByCreatorAsync(string creatorId);

    Task<int> SaveChangesAsync();
}