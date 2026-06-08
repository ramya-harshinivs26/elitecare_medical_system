using MedicalInsurance.Domain.Entities;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces.Repositories;

public interface ISettlementRepository
{
    Task<ClaimEntity?> GetClaimForSettlementAsync(string claimNumber);
    Task<SettlementEntity> CreateSettlementAsync(SettlementEntity settlement);
    Task<SettlementEntity?> GetSettlementByClaimNumberAsync(string claimNumber);
}
