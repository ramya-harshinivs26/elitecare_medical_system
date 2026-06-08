using Microsoft.EntityFrameworkCore;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;

namespace MedicalInsurance.Infrastructure.Repositories
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly MedicalInsuranceDbContext _context;

        public PolicyRepository(
            MedicalInsuranceDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            CustomerPolicyEntity policy,
            CancellationToken cancellationToken)
        {
            await _context.CustomerPolicies
                .AddAsync(policy, cancellationToken);

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        public async Task<CustomerPolicyEntity?>
            GetByPolicyNumberAsync(
                string policyNumber,
                CancellationToken cancellationToken)
        {
            return await _context.CustomerPolicies
                .Include(x => x.PolicyPlan)
                .Include(x => x.Insuree)
                .FirstOrDefaultAsync(
                    x => x.PolicyNumber == policyNumber,
                    cancellationToken);
        }

        public async Task<IEnumerable<CustomerPolicyEntity>>
            GetPoliciesByInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken)
        {
            return await _context.CustomerPolicies
                .Include(x => x.PolicyPlan)
                .Where(x => x.InsureeNumber == insureeNumber)
                .ToListAsync(cancellationToken);
        }

        public async Task<CustomerPolicyEntity?>
            GetLatestPolicyAsync(
                CancellationToken cancellationToken)
        {
            return await _context.CustomerPolicies
                .OrderByDescending(x => x.CreatedDate)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> GetMaxPolicySequenceAsync(
            CancellationToken cancellationToken)
        {
            // Pull all policy numbers from the DB and find the max trailing sequence
            var allNumbers = await _context.CustomerPolicies
                .Select(x => x.PolicyNumber)
                .ToListAsync(cancellationToken);

            int maxSeq = 0;
            foreach (var num in allNumbers)
            {
                if (string.IsNullOrEmpty(num)) continue;
                var parts = num.Split('-');
                if (parts.Length > 0 && int.TryParse(parts[^1], out int seq))
                {
                    if (seq > maxSeq)
                        maxSeq = seq;
                }
            }
            return maxSeq;
        }

        public async Task<bool> PolicyNumberExistsAsync(
            string policyNumber,
            CancellationToken cancellationToken)
        {
            return await _context.CustomerPolicies
                .AnyAsync(x => x.PolicyNumber == policyNumber, cancellationToken);
        }

        public async Task<PolicyPlanEntity?>
            GetPolicyPlanAsync(
                string policyPlanId,
                CancellationToken cancellationToken)
        {
            return await _context.PolicyPlans
                .Include(x => x.Benefits)
                .Include(x => x.Exclusions)
                .FirstOrDefaultAsync(
                    x => x.PolicyPlanId == policyPlanId,
                    cancellationToken);
        }

        public async Task<IEnumerable<PolicyPlanEntity>> GetLatestPolicyPlansAsync(bool onlyActive, CancellationToken cancellationToken)
        {
            var allPlans = await _context.PolicyPlans
                .Include(p => p.Benefits)
                .Include(p => p.Exclusions)
                .Where(p => !onlyActive || p.IsActive)
                .OrderByDescending(p => p.VersionNumber)
                .ToListAsync(cancellationToken);

            return allPlans.GroupBy(p => p.PlanCode).Select(g => g.First());
        }

        public async Task AddPolicyPlanAsync(PolicyPlanEntity policyPlan, CancellationToken cancellationToken)
        {
            await _context.PolicyPlans.AddAsync(policyPlan, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdatePolicyPlanAsync(PolicyPlanEntity policyPlan, CancellationToken cancellationToken)
        {
            _context.PolicyPlans.Update(policyPlan);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<InsureeEntity?>
            GetInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken)
        {
            return await _context.Insurees
                .FirstOrDefaultAsync(
                    x => x.InsureeNumber == insureeNumber,
                    cancellationToken);
        }

        public async Task UpdateAsync(
            CustomerPolicyEntity policy,
            CancellationToken cancellationToken)
        {
            _context.CustomerPolicies.Update(policy);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<CustomerPolicyEntity>>
            GetPendingPoliciesAsync(
                CancellationToken cancellationToken)
        {
            return await _context.CustomerPolicies
                .Include(x => x.PolicyPlan)
                .Include(x => x.Insuree)
                .Where(x => x.PolicyStatus == MedicalInsurance.Domain.Enums.PolicyStatus.PendingApproval)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<PolicyCategoryEntity>> GetCategoriesAsync(CancellationToken cancellationToken)
        {
            return await _context.PolicyCategories
                .Where(c => c.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<PolicySubCategoryEntity>> GetSubCategoriesAsync(CancellationToken cancellationToken)
        {
            return await _context.PolicySubCategories
                .Include(c => c.PolicyCategory)
                .ToListAsync(cancellationToken);
        }

        public async Task AddCategoryAsync(PolicyCategoryEntity category, CancellationToken cancellationToken)
        {
            await _context.PolicyCategories.AddAsync(category, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddSubCategoryAsync(PolicySubCategoryEntity subCategory, CancellationToken cancellationToken)
        {
            await _context.PolicySubCategories.AddAsync(subCategory, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}