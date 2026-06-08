using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MedicalInsurance.Infrastructure.Repositories;

public class SettlementRepository : ISettlementRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public SettlementRepository(MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    public async Task<ClaimEntity?> GetClaimForSettlementAsync(string claimNumber)
    {
        return await _context.Claims
            .Include(c => c.Settlement)
            .Include(c => c.CustomerPolicy)
            .FirstOrDefaultAsync(c => c.ClaimNumber == claimNumber);
    }

    public async Task<SettlementEntity> CreateSettlementAsync(SettlementEntity settlement)
    {
        _context.Settlements.Add(settlement);
        await _context.SaveChangesAsync();
        return settlement;
    }

    public async Task<SettlementEntity?> GetSettlementByClaimNumberAsync(string claimNumber)
    {
        return await _context.Settlements
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ClaimNumber == claimNumber);
    }
}
