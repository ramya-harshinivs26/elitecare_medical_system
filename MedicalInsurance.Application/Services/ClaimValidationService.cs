using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Enums;
using MedicalInsuranceClaim.Domain.Enums;

namespace MedicalInsurance.Application.Services
{
    public class ClaimValidationService
        : IClaimValidationService
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IInsureeRepository _insureeRepository;
        private readonly IClaimRepository _claimRepository;

        public ClaimValidationService(
            IPolicyRepository policyRepository,
            IInsureeRepository insureeRepository,
            IClaimRepository claimRepository)
        {
            _policyRepository = policyRepository;
            _insureeRepository = insureeRepository;
            _claimRepository = claimRepository;
        }

        public async Task ValidateClaimCreationAsync(
            CreateClaimDTO request,
            CancellationToken cancellationToken)
        {
            var policy =
                await _policyRepository
                    .GetByPolicyNumberAsync(
                        request.PolicyNumber,
                        cancellationToken);

            if (policy is null)
            {
                throw new Exception(
                    "Policy does not exist.");
            }

            if (policy.PolicyStatus !=
                PolicyStatus.Active)
            {
                throw new Exception(
                    "Policy is inactive.");
            }

            if (policy.PremiumStatus != MedicalInsurance.Domain.Enums.PremiumStatus.Paid)
            {
                throw new Exception(
                    "Premium payment pending.");
            }

            if (DateTime.UtcNow <
                policy.WaitingPeriodEndDate)
            {
                throw new Exception(
                    "Waiting period not completed.");
            }

            if (request.ClaimAmount >
                policy.RemainingCoverageAmount)
            {
                throw new Exception(
                    "Coverage amount exceeded.");
            }

            var insuree =
                await _insureeRepository
                    .GetByInsureeNumberAsync(
                        request.InsureeNumber);

            if (insuree is null)
            {
                throw new Exception(
                    "Insuree does not exist.");
            }

            if (!insuree.IsActive)
            {
                throw new Exception(
                    "Insuree is inactive.");
            }

            if (request.AdmissionDate >
                request.DischargeDate)
            {
                throw new Exception(
                    "Admission date cannot be after discharge date.");
            }

            if (request.ClaimAmount <= 0)
            {
                throw new Exception(
                    "Claim amount must be greater than zero.");
            }

            var existingClaims = await _claimRepository.GetByPolicyNumberAsync(request.PolicyNumber, cancellationToken);
            bool isDuplicate = existingClaims.Any(c => 
                c.InsureeNumber == request.InsureeNumber &&
                c.HospitalRegistrationNumber == request.HospitalCode &&
                c.Diagnosis.Trim().Equals(request.Diagnosis.Trim(), StringComparison.OrdinalIgnoreCase) &&
                c.AdmissionDate.Date == request.AdmissionDate.Date &&
                c.ClaimStatus != ClaimStatus.Rejected &&
                c.ClaimStatus != ClaimStatus.Settled
            );

            if (isDuplicate)
            {
                throw new Exception("Duplicate Claim: A claim for this diagnosis and admission date is already active.");
            }
        }
    }
}