using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Services
{
    public class CoverageValidationService
        : ICoverageValidationService
    {
        public Task ValidateAsync(
            CustomerPolicyEntity policy,
            decimal claimAmount)
        {
            if (claimAmount >
                policy.RemainingCoverageAmount)
            {
                throw new Exception(
                    "Coverage amount exceeded.");
            }

            return Task.CompletedTask;
        }
        public bool HasCoverage(
             decimal claimAmount,
             decimal remainingCoverage)
        {
            return claimAmount <= remainingCoverage;
        }
    }

}