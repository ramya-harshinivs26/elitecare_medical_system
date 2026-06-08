using AutoMapper;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Application.Services
{
    /// <summary>
    /// Policy service responsible for managing customer policies,
    /// including creation and retrieval by policy number.
    /// </summary>
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IPolicyNumberGenerator _policyNumberGenerator;
        private readonly IWaitingPeriodCalculator _waitingPeriodCalculator;
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor for PolicyService, injecting necessary dependencies for repository access,
        /// number generation, waiting period calculation, and mapping.
        /// </summary>

        public PolicyService(
            IPolicyRepository policyRepository,
            IPolicyNumberGenerator policyNumberGenerator,
            IWaitingPeriodCalculator waitingPeriodCalculator,
            IMapper mapper)
        {
            _policyRepository = policyRepository;
            _policyNumberGenerator = policyNumberGenerator;
            _waitingPeriodCalculator = waitingPeriodCalculator;
            _mapper = mapper;
        }
        /// <summary>
        /// Creates a new customer policy based on the provided request data, 
        /// including validation of insuree and policy plan,
        /// initialization of policy details, and saving to the repository.
        /// </summary>
       
        public async Task<ApiResponse<CustomerPolicyResponseDTO>>
            CreatePolicyAsync(
                CreateCustomerPolicyDTO request,
                CancellationToken cancellationToken)
        {
            var insuree =
                await _policyRepository.GetInsureeAsync(
                    request.InsureeNumber,
                    cancellationToken);

            if (insuree == null)
            {
                return new ApiResponse<CustomerPolicyResponseDTO>(
                    false,
                    "Insuree not found.",
                    null);
            }

            var plan =
                await _policyRepository.GetPolicyPlanAsync(
                    request.PolicyPlanId,
                    cancellationToken);

            if (plan == null)
            {
                return new ApiResponse<CustomerPolicyResponseDTO>(
                    false,
                    "Policy plan not found.",
                    null);
            }

            int age = DateTime.Today.Year - insuree.DateOfBirth.Year;
            if (insuree.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < plan.MinimumEligibleAge || age > plan.MaximumEligibleAge)
            {
                return new ApiResponse<CustomerPolicyResponseDTO>(
                    false,
                    $"Insuree age ({age}) is not eligible for this policy plan (Eligible: {plan.MinimumEligibleAge}-{plan.MaximumEligibleAge}).",
                    null);
            }

            var policy =
                _mapper.Map<CustomerPolicyEntity>(request);

            policy.PolicyNumber =
                await _policyNumberGenerator.GenerateAsync(
                    plan.PolicyPlanId,
                    cancellationToken);

            policy.PolicyEndDate =
                request.PolicyStartDate.AddMonths(plan.PolicyDurationMonths > 0 ? plan.PolicyDurationMonths : 12);

            policy.WaitingPeriodEndDate =
                _waitingPeriodCalculator.Calculate(
                    request.PolicyStartDate,
                    plan.WaitingPeriodMonths);

            policy.PremiumAmount =
                plan.PremiumAmount;

            policy.CoverageAmount =
                plan.CoverageAmount;

            policy.RemainingCoverageAmount =
                plan.CoverageAmount;

            policy.PolicyStatus =
                PolicyStatus.Active;

            policy.CreatedDate =
                DateTime.UtcNow;

            policy.IsActive = true;

            await _policyRepository.AddAsync(
                policy,
                cancellationToken);

            var response =
                _mapper.Map<CustomerPolicyResponseDTO>(
                    policy);

            return new ApiResponse<CustomerPolicyResponseDTO>(
                true,
                "Policy created successfully.",
                response);
        }

        public async Task<ApiResponse<CustomerPolicyResponseDTO>>
            GetPolicyByNumberAsync(
                string policyNumber,
                CancellationToken cancellationToken)
        {
            var policy =
                await _policyRepository.GetByPolicyNumberAsync(
                    policyNumber,
                    cancellationToken);

            if (policy == null)
            {
                return new ApiResponse<CustomerPolicyResponseDTO>(
                    false,
                    "Policy not found.",
                    null);
            }

            var response =
                _mapper.Map<CustomerPolicyResponseDTO>(
                    policy);

            return new ApiResponse<CustomerPolicyResponseDTO>(
                true,
                "Policy retrieved successfully.",
                response);
        }

        public async Task<ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>>
            GetPoliciesByInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken)
        {
            var policies =
                await _policyRepository.GetPoliciesByInsureeAsync(
                    insureeNumber,
                    cancellationToken);

            var response =
                _mapper.Map<IEnumerable<CustomerPolicyResponseDTO>>(
                    policies);

            return new ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>(
                true,
                "Policies retrieved successfully.",
                response);
        }

        public async Task<ApiResponse<CustomerPolicyResponseDTO>>
            ApprovePolicyAsync(
                string policyNumber,
                CancellationToken cancellationToken)
        {
            var policy = await _policyRepository.GetByPolicyNumberAsync(policyNumber, cancellationToken);
            if (policy == null)
            {
                return new ApiResponse<CustomerPolicyResponseDTO>(false, "Policy not found.", null);
            }

            policy.PolicyStatus = PolicyStatus.Active;
            await _policyRepository.UpdateAsync(policy, cancellationToken);

            var response = _mapper.Map<CustomerPolicyResponseDTO>(policy);
            return new ApiResponse<CustomerPolicyResponseDTO>(true, "Policy approved and activated successfully.", response);
        }

        public async Task<ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>>
            GetPendingPoliciesAsync(
                CancellationToken cancellationToken)
        {
            var policies = await _policyRepository.GetPendingPoliciesAsync(cancellationToken);
            var response = _mapper.Map<IEnumerable<CustomerPolicyResponseDTO>>(policies);

            return new ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>(
                true,
                "Pending policies retrieved successfully.",
                response);
        }
    }
}