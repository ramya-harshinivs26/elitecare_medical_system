using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Entities
{
    public class PolicyPlanEntity : BaseEntity
    {
        public string PolicyPlanId { get; set; }
            = string.Empty;

        public string PolicyCategoryId { get; set; }
            = string.Empty;

        public string PolicySubCategoryId { get; set; }
            = string.Empty;

        public string PlanName { get; set; }
            = string.Empty;

        public decimal CoverageAmount { get; set; }

        public decimal PremiumAmount { get; set; }

        public int WaitingPeriodMonths { get; set; }

        public decimal RoomRentLimitPerDay { get; set; }

        public decimal CoPayPercentage { get; set; }
        
        public decimal DeductibleAmount { get; set; }

        public bool IsCashlessAvailable { get; set; }

        public string Description { get; set; }
            = string.Empty;

        public string PlanCode { get; set; } = string.Empty;

        public int PolicyDurationMonths { get; set; }

        public int MinimumEligibleAge { get; set; }

        public int MaximumEligibleAge { get; set; }

        public bool IsActive { get; set; } = true;

        public int VersionNumber { get; set; } = 1;

        public PolicyCategoryEntity PolicyCategory { get; set; }
            = null!;

        public PolicySubCategoryEntity PolicySubCategory { get; set; }
            = null!;

        public ICollection<CustomerPolicyEntity>
            CustomerPolicies
        { get; set; }
                = new List<CustomerPolicyEntity>();

        public ICollection<PolicyBenefitEntity> Benefits { get; set; } = new List<PolicyBenefitEntity>();

        public ICollection<PolicyExclusionEntity> Exclusions { get; set; } = new List<PolicyExclusionEntity>();
    }
}