using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IPolicyService
    {
        Task<ApiResponse<CustomerPolicyResponseDTO>>
            CreatePolicyAsync(
                CreateCustomerPolicyDTO request,
                CancellationToken cancellationToken);

        Task<ApiResponse<CustomerPolicyResponseDTO>>
            GetPolicyByNumberAsync(
                string policyNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>>
            GetPoliciesByInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<CustomerPolicyResponseDTO>>
            ApprovePolicyAsync(
                string policyNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>>
            GetPendingPoliciesAsync(
                CancellationToken cancellationToken);
    }
}