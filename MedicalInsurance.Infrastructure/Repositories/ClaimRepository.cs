using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalInsurance.Infrastructure.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly MedicalInsuranceDbContext _context;
        private readonly ILogger<ClaimRepository> _logger;

        public ClaimRepository(
            MedicalInsuranceDbContext context,
            ILogger<ClaimRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task AddAsync(
            ClaimEntity claim,
            CancellationToken cancellationToken)
        {
            _logger.LogDebug("Adding new claim {ClaimNumber} to database", claim.ClaimNumber);
            await _context.Claims
                .AddAsync(claim, cancellationToken);

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        public async Task UpdateAsync(
            ClaimEntity claim,
            CancellationToken cancellationToken)
        {
            _context.Claims.Update(claim);

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        public async Task<ClaimEntity?>
            GetByClaimNumberAsync(
                string claimNumber,
                CancellationToken cancellationToken)
        {
            return await _context.Claims
                .Include(x => x.ClaimDocuments)
                .FirstOrDefaultAsync(
                    x => x.ClaimNumber == claimNumber,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<ClaimEntity>> GetByPolicyNumberAsync(
                string policyNumber,
                CancellationToken cancellationToken)
        {
            return await _context.Claims
                .Where(x =>
                    x.PolicyNumber == policyNumber)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ClaimEntity>> GetByInsureeNumberAsync(
            string insureeNumber,
            CancellationToken cancellationToken)
        {
            return await _context.Claims
                .Where(x =>
                    x.InsureeNumber == insureeNumber)
                .ToListAsync(cancellationToken);
        }

        public async Task<ClaimEntity?>
            GetLatestClaimAsync(
                CancellationToken cancellationToken)
        {
            return await _context.Claims
                .OrderByDescending(x =>
                    x.CreatedDate)
                .FirstOrDefaultAsync(
                    cancellationToken);
        }

        public async Task<IReadOnlyList<ClaimEntity>> GetPendingClaimsAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Claims
                .Where(x => x.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Submitted 
                         || x.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.UnderReview)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ClaimEntity>> GetClaimsByCreatorAsync(
            string createdBy,
            CancellationToken cancellationToken)
        {
            // Note: In a real system, we'd map 'createdBy' (the Hospital User's Email/Id) 
            // to a specific Hospital and filter by that Hospital's ID.
            // For now, returning all or filtering by HospitalName if it was passed.
            return await _context.Claims
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ClaimEntity>> GetClaimsByHospitalAsync(
            string hospitalCode,
            CancellationToken cancellationToken)
        {
            return await _context.Claims
                .Where(x => x.HospitalRegistrationNumber == hospitalCode || 
                            (x.Hospital != null && x.Hospital.HospitalCode == hospitalCode))
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ClaimEntity>> GetApprovedClaimsAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Claims
                .Where(x => x.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(
    CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(
                cancellationToken);
        }
    }
}

