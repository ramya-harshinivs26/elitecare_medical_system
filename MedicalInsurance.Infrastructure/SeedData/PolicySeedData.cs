using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Infrastructure.SeedData
{
    public static class PolicySeedData
    {
        public static List<PolicyCategoryEntity> GetPolicyCategories()
        {
            return new List<PolicyCategoryEntity>
            {
                new()
                {
                    PolicyCategoryId = "CAT-IND-001",
                    CategoryName = "Individual Health",
                    Description = "Individual health insurance",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicyCategoryId = "CAT-FAM-001",
                    CategoryName = "Family Floater",
                    Description = "Family floater insurance",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicyCategoryId = "CAT-GRP-001",
                    CategoryName = "Group Health",
                    Description = "Corporate group health insurance",
                    IsActive = true,
                    CreatedDate =new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicyCategoryId = "CAT-CRI-001",
                    CategoryName = "Critical Illness",
                    Description = "Critical illness coverage",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicyCategoryId = "CAT-MAT-001",
                    CategoryName = "Maternity",
                    Description = "Maternity insurance",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicyCategoryId = "CAT-PAC-001",
                    CategoryName = "Personal Accident",
                    Description = "Personal accident insurance",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            };
        }

        public static List<PolicySubCategoryEntity> GetPolicySubCategories()
        {
            return new List<PolicySubCategoryEntity>
            {
                new()
                {
                    PolicySubCategoryId = "SUB-IND-BAS-001",
                    PolicyCategoryId = "CAT-IND-001",
                    SubCategoryName = "Basic Individual",
                    Description = "Basic individual plan",
                    IsActive = true,
                    CreatedDate =new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicySubCategoryId = "SUB-IND-COM-001",
                    PolicyCategoryId = "CAT-IND-001",
                    SubCategoryName = "Comprehensive Individual",
                    Description = "Comprehensive individual plan",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new()
                {
                    PolicySubCategoryId = "SUB-GRP-COR-001",
                    PolicyCategoryId = "CAT-GRP-001",
                    SubCategoryName = "Corporate Employee",
                    Description = "Corporate employee plan",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            };
        }

        public static List<PolicyPlanEntity> GetPolicyPlans()
        {
            return new List<PolicyPlanEntity>
            {
                new()
                {
                    PolicyPlanId = "PLN-IND-BAS-SIL-001",
                    PolicyCategoryId = "CAT-IND-001",
                    PolicySubCategoryId = "SUB-IND-BAS-001",
                    PlanName = "Silver",
                    PlanCode = "IND-SIL-01",
                    PolicyDurationMonths = 12,
                    MinimumEligibleAge = 18,
                    MaximumEligibleAge = 65,
                    IsActive = true,
                    VersionNumber = 1,
                    CoverageAmount = 300000,
                    PremiumAmount = 5000,
                    WaitingPeriodMonths = 12,
                    RoomRentLimitPerDay = 3000,
                    CoPayPercentage = 10,
                    DeductibleAmount = 2000,
                    IsCashlessAvailable = true,
                    Description = "Silver individual plan",
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                new()
                {
                    PolicyPlanId = "PLN-IND-BAS-GOL-001",
                    PolicyCategoryId = "CAT-IND-001",
                    PolicySubCategoryId = "SUB-IND-BAS-001",
                    PlanName = "Gold",
                    PlanCode = "IND-GOL-01",
                    PolicyDurationMonths = 12,
                    MinimumEligibleAge = 18,
                    MaximumEligibleAge = 65,
                    IsActive = true,
                    VersionNumber = 1,
                    CoverageAmount = 500000,
                    PremiumAmount = 8500,
                    WaitingPeriodMonths = 12,
                    RoomRentLimitPerDay = 7000,
                    CoPayPercentage = 5,
                    DeductibleAmount = 1000,
                    IsCashlessAvailable = true,
                    Description = "Gold individual plan",
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                new()
                {
                    PolicyPlanId = "PLN-IND-BAS-PLA-001",
                    PolicyCategoryId = "CAT-IND-001",
                    PolicySubCategoryId = "SUB-IND-BAS-001",
                    PlanName = "Platinum",
                    PlanCode = "IND-PLA-01",
                    PolicyDurationMonths = 12,
                    MinimumEligibleAge = 18,
                    MaximumEligibleAge = 65,
                    IsActive = true,
                    VersionNumber = 1,
                    CoverageAmount = 1000000,
                    PremiumAmount = 15000,
                    WaitingPeriodMonths = 6,
                    RoomRentLimitPerDay = 999999,
                    CoPayPercentage = 0,
                    DeductibleAmount = 0,
                    IsCashlessAvailable = true,
                    Description = "Platinum individual plan",
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                new()
                {
                    PolicyPlanId = "PLN-GRP-COR-SIL-001",
                    PolicyCategoryId = "CAT-GRP-001",
                    PolicySubCategoryId = "SUB-GRP-COR-001",
                    PlanName = "Silver",
                    PlanCode = "GRP-SIL-01",
                    PolicyDurationMonths = 12,
                    MinimumEligibleAge = 18,
                    MaximumEligibleAge = 60,
                    IsActive = true,
                    VersionNumber = 1,
                    CoverageAmount = 500000,
                    PremiumAmount = 4500,
                    WaitingPeriodMonths = 6,
                    RoomRentLimitPerDay = 3000,
                    CoPayPercentage = 10,
                    DeductibleAmount = 2000,
                    IsCashlessAvailable = true,
                    Description = "Corporate Silver Plan",
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                new()
                {
                    PolicyPlanId = "PLN-GRP-COR-GOL-001",
                    PolicyCategoryId = "CAT-GRP-001",
                    PolicySubCategoryId = "SUB-GRP-COR-001",
                    PlanName = "Gold",
                    PlanCode = "GRP-GOL-01",
                    PolicyDurationMonths = 12,
                    MinimumEligibleAge = 18,
                    MaximumEligibleAge = 60,
                    IsActive = true,
                    VersionNumber = 1,
                    CoverageAmount = 750000,
                    PremiumAmount = 7000,
                    WaitingPeriodMonths = 6,
                    RoomRentLimitPerDay = 7000,
                    CoPayPercentage = 5,
                    DeductibleAmount = 1000,
                    IsCashlessAvailable = true,
                    Description = "Corporate Gold Plan",
                    CreatedDate = new DateTime(2024, 1, 1)
                },

                new()
                {
                    PolicyPlanId = "PLN-GRP-COR-PLA-001",
                    PolicyCategoryId = "CAT-GRP-001",
                    PolicySubCategoryId = "SUB-GRP-COR-001",
                    PlanName = "Platinum",
                    PlanCode = "GRP-PLA-01",
                    PolicyDurationMonths = 12,
                    MinimumEligibleAge = 18,
                    MaximumEligibleAge = 60,
                    IsActive = true,
                    VersionNumber = 1,
                    CoverageAmount = 1500000,
                    PremiumAmount = 12000,
                    WaitingPeriodMonths = 3,
                    RoomRentLimitPerDay = 999999,
                    CoPayPercentage = 0,
                    DeductibleAmount = 0,
                    IsCashlessAvailable = true,
                    Description = "Corporate Platinum Plan",
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            };
        }

        public static List<PolicyBenefitEntity> GetPolicyBenefits()
        {
            return new List<PolicyBenefitEntity>
            {
                new() { PolicyBenefitId = "BEN-01", PolicyPlanId = "PLN-IND-BAS-SIL-001", BenefitName = "Hospitalization Coverage", Description = "Covers room rent, nursing, boarding expenses.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-02", PolicyPlanId = "PLN-IND-BAS-SIL-001", BenefitName = "Ambulance Charges", Description = "Coverage up to ₹2,000 per hospitalization.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-03", PolicyPlanId = "PLN-IND-BAS-GOL-001", BenefitName = "Hospitalization Coverage", Description = "Covers room rent, nursing, boarding expenses.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-04", PolicyPlanId = "PLN-IND-BAS-GOL-001", BenefitName = "Ambulance Charges", Description = "Coverage up to ₹5,000 per hospitalization.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-05", PolicyPlanId = "PLN-IND-BAS-GOL-001", BenefitName = "Day Care Procedures", Description = "Covers day care procedures requiring less than 24 hours hospitalization.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-06", PolicyPlanId = "PLN-IND-BAS-PLA-001", BenefitName = "Comprehensive Hospitalization", Description = "No limit on room rent or nursing.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-07", PolicyPlanId = "PLN-IND-BAS-PLA-001", BenefitName = "Ambulance Charges", Description = "Actuals covered.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyBenefitId = "BEN-08", PolicyPlanId = "PLN-IND-BAS-PLA-001", BenefitName = "Pre and Post Hospitalization", Description = "60 days pre and 90 days post covered.", CreatedDate = new DateTime(2024, 1, 1) }
            };
        }

        public static List<PolicyExclusionEntity> GetPolicyExclusions()
        {
            return new List<PolicyExclusionEntity>
            {
                new() { PolicyExclusionId = "EXC-01", PolicyPlanId = "PLN-IND-BAS-SIL-001", ExclusionName = "Cosmetic Surgery", Description = "Unless required due to an accident.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyExclusionId = "EXC-02", PolicyPlanId = "PLN-IND-BAS-SIL-001", ExclusionName = "Experimental Treatment", Description = "Unproven or experimental treatments are not covered.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyExclusionId = "EXC-03", PolicyPlanId = "PLN-IND-BAS-GOL-001", ExclusionName = "Cosmetic Surgery", Description = "Unless required due to an accident.", CreatedDate = new DateTime(2024, 1, 1) },
                new() { PolicyExclusionId = "EXC-04", PolicyPlanId = "PLN-IND-BAS-PLA-001", ExclusionName = "Self-Inflicted Injury", Description = "Intentional self-injury or suicide attempt.", CreatedDate = new DateTime(2024, 1, 1) }
            };
        }
    }
}
