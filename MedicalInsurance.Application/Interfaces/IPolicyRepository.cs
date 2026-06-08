using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IPolicyRepository
    {
        Task AddAsync(
            CustomerPolicyEntity policy,
            CancellationToken cancellationToken);

        Task<CustomerPolicyEntity?>
            GetByPolicyNumberAsync(
                string policyNumber,
                CancellationToken cancellationToken);

        Task<IEnumerable<CustomerPolicyEntity>>
            GetPoliciesByInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken);

        Task<CustomerPolicyEntity?>
            GetLatestPolicyAsync(
                CancellationToken cancellationToken);

        /// <summary>
        /// Returns the highest sequence number found across ALL existing policy numbers.
        /// Used by the policy number generator to guarantee uniqueness.
        /// </summary>
        Task<int> GetMaxPolicySequenceAsync(
            CancellationToken cancellationToken);

        /// <summary>
        /// Returns true if a policy with the given policy number already exists.
        /// </summary>
        Task<bool> PolicyNumberExistsAsync(
            string policyNumber,
            CancellationToken cancellationToken);

        Task<PolicyPlanEntity?>
            GetPolicyPlanAsync(
                string policyPlanId,
                CancellationToken cancellationToken);

        Task<IEnumerable<PolicyPlanEntity>>
            GetLatestPolicyPlansAsync(
                bool onlyActive,
                CancellationToken cancellationToken);

        Task AddPolicyPlanAsync(
            PolicyPlanEntity policyPlan,
            CancellationToken cancellationToken);

        Task UpdatePolicyPlanAsync(
            PolicyPlanEntity policyPlan,
            CancellationToken cancellationToken);

        Task<InsureeEntity?>
            GetInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken);

        Task UpdateAsync(
            CustomerPolicyEntity policy,
            CancellationToken cancellationToken);

        Task<IEnumerable<CustomerPolicyEntity>>
            GetPendingPoliciesAsync(
                CancellationToken cancellationToken);

        Task<IEnumerable<PolicyCategoryEntity>> GetCategoriesAsync(CancellationToken cancellationToken);
        Task<IEnumerable<PolicySubCategoryEntity>> GetSubCategoriesAsync(CancellationToken cancellationToken);
        Task AddCategoryAsync(PolicyCategoryEntity category, CancellationToken cancellationToken);
        Task AddSubCategoryAsync(PolicySubCategoryEntity subCategory, CancellationToken cancellationToken);
    }
}