using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IPolicyManagementService
    {
        Task<ApiResponse<IEnumerable<PolicyPlanDTO>>> GetLatestPolicyPlansAsync(bool onlyActive, CancellationToken cancellationToken = default);
        
        Task<ApiResponse<PolicyPlanDTO>> GetPolicyPlanByIdAsync(string policyPlanId, CancellationToken cancellationToken = default);
        
        Task<ApiResponse<PolicyPlanDTO>> CreatePlanAsync(CreatePolicyPlanDTO dto, CancellationToken cancellationToken = default);
        
        Task<ApiResponse<PolicyPlanDTO>> UpdatePlanAsync(UpdatePolicyPlanDTO dto, CancellationToken cancellationToken = default);
        
        Task<ApiResponse<bool>> TogglePlanStatusAsync(string policyPlanId, CancellationToken cancellationToken = default);

        Task<ApiResponse<IEnumerable<PolicyCategoryDTO>>> GetCategoriesAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<PolicyCategoryDTO>> CreateCategoryAsync(CreatePolicyCategoryDTO dto, CancellationToken cancellationToken = default);

        Task<ApiResponse<IEnumerable<PolicySubCategoryDTO>>> GetSubCategoriesAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<PolicySubCategoryDTO>> CreateSubCategoryAsync(CreatePolicySubCategoryDTO dto, CancellationToken cancellationToken = default);
    }
}
