using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTO
{
    public class PolicyBenefitDTO
    {
        public string PolicyBenefitId { get; set; } = string.Empty;
        public string BenefitName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class PolicyExclusionDTO
    {
        public string PolicyExclusionId { get; set; } = string.Empty;
        public string ExclusionName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class PolicyCategoryDTO
    {
        public string PolicyCategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class PolicySubCategoryDTO
    {
        public string PolicySubCategoryId { get; set; } = string.Empty;
        public string PolicyCategoryId { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreatePolicyCategoryDTO
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class CreatePolicySubCategoryDTO
    {
        [Required]
        public string PolicyCategoryId { get; set; } = string.Empty;
        [Required]
        public string SubCategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class PolicyPlanDTO
    {
        public string PolicyPlanId { get; set; } = string.Empty;
        public string PolicyCategoryId { get; set; } = string.Empty;
        public string PolicySubCategoryId { get; set; } = string.Empty;
        public string PlanCode { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePremiumAmount { get; set; }
        public decimal CoverageAmount { get; set; }
        public int PolicyDurationMonths { get; set; }
        public decimal CoPayPercentage { get; set; }
        public decimal DeductibleAmount { get; set; }
        public int MinAgeEligible { get; set; }
        public int MaxAgeEligible { get; set; }
        public int VersionNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<PolicyBenefitDTO> Benefits { get; set; } = new();
        public List<PolicyExclusionDTO> Exclusions { get; set; } = new();
    }

    public class CreatePolicyPlanDTO
    {
        [Required]
        public string PolicyCategoryId { get; set; } = string.Empty;

        [Required]
        public string PolicySubCategoryId { get; set; } = string.Empty;

        [Required]
        public string PlanCode { get; set; } = string.Empty;

        [Required]
        public string PlanName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal BasePremiumAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CoverageAmount { get; set; }

        [Range(1, 1200)]
        public int PolicyDurationMonths { get; set; }

        [Range(0, 100)]
        public decimal CoPayPercentage { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DeductibleAmount { get; set; }

        [Range(0, 150)]
        public int MinAgeEligible { get; set; }

        [Range(0, 150)]
        public int MaxAgeEligible { get; set; }

        public List<PolicyBenefitDTO> Benefits { get; set; } = new();
        public List<PolicyExclusionDTO> Exclusions { get; set; } = new();
    }

    public class UpdatePolicyPlanDTO : CreatePolicyPlanDTO
    {
        // When updating, we might want to carry over the existing ID, 
        // but if we are VERSIONING, an update actually creates a new entity. 
        // In our plan, an update archives the old and creates a new one.
        // So the DTO just contains the changes. We can pass the old PlanCode.
        // But for a true update (like fixing a typo without versioning), we'd need ID.
        // Let's include the ID so the service knows WHICH plan we are updating.
        [Required]
        public string PolicyPlanId { get; set; } = string.Empty;
    }
}
