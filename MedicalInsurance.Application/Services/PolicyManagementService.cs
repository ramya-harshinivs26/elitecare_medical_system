using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Services
{
    public class PolicyManagementService : IPolicyManagementService
    {
        private readonly IPolicyRepository _policyRepository;

        public PolicyManagementService(IPolicyRepository policyRepository)
        {
            _policyRepository = policyRepository;
        }

        public async Task<ApiResponse<IEnumerable<PolicyPlanDTO>>> GetLatestPolicyPlansAsync(bool onlyActive, CancellationToken cancellationToken = default)
        {
            var plans = await _policyRepository.GetLatestPolicyPlansAsync(onlyActive, cancellationToken);
            var dtos = plans.Select(MapToDTO).ToList();
            return ApiResponse<IEnumerable<PolicyPlanDTO>>.SuccessResponse(dtos, "Successfully retrieved latest policy plans.");
        }

        public async Task<ApiResponse<PolicyPlanDTO>> GetPolicyPlanByIdAsync(string policyPlanId, CancellationToken cancellationToken = default)
        {
            var plan = await _policyRepository.GetPolicyPlanAsync(policyPlanId, cancellationToken);
            if (plan == null)
            {
                return ApiResponse<PolicyPlanDTO>.Failure("Policy plan not found.");
            }

            return ApiResponse<PolicyPlanDTO>.SuccessResponse(MapToDTO(plan), "Policy plan retrieved successfully.");
        }

        public async Task<ApiResponse<PolicyPlanDTO>> CreatePlanAsync(CreatePolicyPlanDTO dto, CancellationToken cancellationToken = default)
        {
            // Always starts at version 1
            var entity = new PolicyPlanEntity
            {
                PolicyPlanId = Guid.NewGuid().ToString(),
                PolicyCategoryId = dto.PolicyCategoryId,
                PolicySubCategoryId = dto.PolicySubCategoryId,
                PlanCode = dto.PlanCode,
                PlanName = dto.PlanName,
                Description = dto.Description,
                PremiumAmount = dto.BasePremiumAmount,
                CoverageAmount = dto.CoverageAmount,
                PolicyDurationMonths = dto.PolicyDurationMonths,
                CoPayPercentage = dto.CoPayPercentage,
                DeductibleAmount = dto.DeductibleAmount,
                MinimumEligibleAge = dto.MinAgeEligible,
                MaximumEligibleAge = dto.MaxAgeEligible,
                VersionNumber = 1,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                Benefits = dto.Benefits.Select(b => new PolicyBenefitEntity
                {
                    PolicyBenefitId = Guid.NewGuid().ToString(),
                    BenefitName = b.BenefitName,
                    Description = b.Description
                }).ToList(),
                Exclusions = dto.Exclusions.Select(e => new PolicyExclusionEntity
                {
                    PolicyExclusionId = Guid.NewGuid().ToString(),
                    ExclusionName = e.ExclusionName,
                    Description = e.Description
                }).ToList()
            };

            await _policyRepository.AddPolicyPlanAsync(entity, cancellationToken);

            return ApiResponse<PolicyPlanDTO>.SuccessResponse(MapToDTO(entity), "Policy plan created successfully.");
        }

        public async Task<ApiResponse<PolicyPlanDTO>> UpdatePlanAsync(UpdatePolicyPlanDTO dto, CancellationToken cancellationToken = default)
        {
            // Find existing plan
            var existingPlan = await _policyRepository.GetPolicyPlanAsync(dto.PolicyPlanId, cancellationToken);
            if (existingPlan == null)
            {
                return ApiResponse<PolicyPlanDTO>.Failure("Original policy plan not found.");
            }

            // Versioning Logic:
            // 1. Deactivate the old plan
            existingPlan.IsActive = false;
            existingPlan.UpdatedDate = DateTime.UtcNow;
            await _policyRepository.UpdatePolicyPlanAsync(existingPlan, cancellationToken);

            // 2. Create the new plan with VersionNumber + 1
            var newPlan = new PolicyPlanEntity
            {
                PolicyPlanId = Guid.NewGuid().ToString(),
                PolicyCategoryId = dto.PolicyCategoryId,
                PolicySubCategoryId = dto.PolicySubCategoryId,
                PlanCode = dto.PlanCode, // keep same plan code
                PlanName = dto.PlanName,
                Description = dto.Description,
                PremiumAmount = dto.BasePremiumAmount,
                CoverageAmount = dto.CoverageAmount,
                PolicyDurationMonths = dto.PolicyDurationMonths,
                CoPayPercentage = dto.CoPayPercentage,
                DeductibleAmount = dto.DeductibleAmount,
                MinimumEligibleAge = dto.MinAgeEligible,
                MaximumEligibleAge = dto.MaxAgeEligible,
                VersionNumber = existingPlan.VersionNumber + 1, // increment version
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                Benefits = dto.Benefits.Select(b => new PolicyBenefitEntity
                {
                    PolicyBenefitId = Guid.NewGuid().ToString(),
                    BenefitName = b.BenefitName,
                    Description = b.Description
                }).ToList(),
                Exclusions = dto.Exclusions.Select(e => new PolicyExclusionEntity
                {
                    PolicyExclusionId = Guid.NewGuid().ToString(),
                    ExclusionName = e.ExclusionName,
                    Description = e.Description
                }).ToList()
            };

            await _policyRepository.AddPolicyPlanAsync(newPlan, cancellationToken);

            return ApiResponse<PolicyPlanDTO>.SuccessResponse(MapToDTO(newPlan), $"Policy plan updated successfully. New version is {newPlan.VersionNumber}.");
        }

        public async Task<ApiResponse<bool>> TogglePlanStatusAsync(string policyPlanId, CancellationToken cancellationToken = default)
        {
            var existingPlan = await _policyRepository.GetPolicyPlanAsync(policyPlanId, cancellationToken);
            if (existingPlan == null)
            {
                return ApiResponse<bool>.Failure("Policy plan not found.");
            }

            existingPlan.IsActive = !existingPlan.IsActive;
            existingPlan.UpdatedDate = DateTime.UtcNow;

            await _policyRepository.UpdatePolicyPlanAsync(existingPlan, cancellationToken);

            string action = existingPlan.IsActive ? "activated" : "deactivated";
            return ApiResponse<bool>.SuccessResponse(existingPlan.IsActive, $"Policy plan {action} successfully.");
        }

        private static PolicyPlanDTO MapToDTO(PolicyPlanEntity entity)
        {
            return new PolicyPlanDTO
            {
                PolicyPlanId = entity.PolicyPlanId,
                PolicyCategoryId = entity.PolicyCategoryId,
                PolicySubCategoryId = entity.PolicySubCategoryId,
                PlanCode = entity.PlanCode,
                PlanName = entity.PlanName,
                Description = entity.Description,
                BasePremiumAmount = entity.PremiumAmount,
                CoverageAmount = entity.CoverageAmount,
                PolicyDurationMonths = entity.PolicyDurationMonths,
                CoPayPercentage = entity.CoPayPercentage,
                DeductibleAmount = entity.DeductibleAmount,
                MinAgeEligible = entity.MinimumEligibleAge,
                MaxAgeEligible = entity.MaximumEligibleAge,
                VersionNumber = entity.VersionNumber,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                UpdatedDate = entity.UpdatedDate,
                Benefits = entity.Benefits?.Select(b => new PolicyBenefitDTO
                {
                    PolicyBenefitId = b.PolicyBenefitId,
                    BenefitName = b.BenefitName,
                    Description = b.Description
                }).ToList() ?? new List<PolicyBenefitDTO>(),
                Exclusions = entity.Exclusions?.Select(e => new PolicyExclusionDTO
                {
                    PolicyExclusionId = e.PolicyExclusionId,
                    ExclusionName = e.ExclusionName,
                    Description = e.Description
                })?.ToList() ?? new List<PolicyExclusionDTO>()
            };
        }

        public async Task<ApiResponse<IEnumerable<PolicyCategoryDTO>>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _policyRepository.GetCategoriesAsync(cancellationToken);
            var dtos = categories.Select(c => new PolicyCategoryDTO
            {
                PolicyCategoryId = c.PolicyCategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedDate = c.CreatedDate
            });

            return ApiResponse<IEnumerable<PolicyCategoryDTO>>.SuccessResponse(dtos, "Categories retrieved.");
        }

        public async Task<ApiResponse<PolicyCategoryDTO>> CreateCategoryAsync(CreatePolicyCategoryDTO dto, CancellationToken cancellationToken = default)
        {
            var category = new PolicyCategoryEntity
            {
                PolicyCategoryId = "CAT-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            await _policyRepository.AddCategoryAsync(category, cancellationToken);

            var categoryDto = new PolicyCategoryDTO
            {
                PolicyCategoryId = category.PolicyCategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedDate = category.CreatedDate
            };

            return ApiResponse<PolicyCategoryDTO>.SuccessResponse(categoryDto, "Category created successfully.");
        }

        public async Task<ApiResponse<IEnumerable<PolicySubCategoryDTO>>> GetSubCategoriesAsync(CancellationToken cancellationToken = default)
        {
            var subCategories = await _policyRepository.GetSubCategoriesAsync(cancellationToken);
            var dtos = subCategories.Select(c => new PolicySubCategoryDTO
            {
                PolicySubCategoryId = c.PolicySubCategoryId,
                PolicyCategoryId = c.PolicyCategoryId,
                SubCategoryName = c.SubCategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedDate = c.CreatedDate
            });

            return ApiResponse<IEnumerable<PolicySubCategoryDTO>>.SuccessResponse(dtos, "Subcategories retrieved.");
        }

        public async Task<ApiResponse<PolicySubCategoryDTO>> CreateSubCategoryAsync(CreatePolicySubCategoryDTO dto, CancellationToken cancellationToken = default)
        {
            var subCategory = new PolicySubCategoryEntity
            {
                PolicySubCategoryId = "SUB-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                PolicyCategoryId = dto.PolicyCategoryId,
                SubCategoryName = dto.SubCategoryName,
                Description = dto.Description,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            await _policyRepository.AddSubCategoryAsync(subCategory, cancellationToken);

            var subCategoryDto = new PolicySubCategoryDTO
            {
                PolicySubCategoryId = subCategory.PolicySubCategoryId,
                PolicyCategoryId = subCategory.PolicyCategoryId,
                SubCategoryName = subCategory.SubCategoryName,
                Description = subCategory.Description,
                IsActive = subCategory.IsActive,
                CreatedDate = subCategory.CreatedDate
            };

            return ApiResponse<PolicySubCategoryDTO>.SuccessResponse(subCategoryDto, "SubCategory created successfully.");
        }
    }
}
