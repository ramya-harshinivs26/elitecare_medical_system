using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Domain.Entities
{
    public class CustomerPolicyEntity : BaseEntity
    {
        public string PolicyNumber { get; set; }
            = string.Empty;

        public string InsureeNumber { get; set; }
            = string.Empty;

        public string PolicyPlanId { get; set; }
            = string.Empty;

        public DateTime PolicyStartDate { get; set; }

        public DateTime PolicyEndDate { get; set; }

        public DateTime WaitingPeriodEndDate { get; set; }

        public decimal PremiumAmount { get; set; }

        public PremiumStatus PremiumStatus { get; set; }

        public decimal CoverageAmount { get; set; }

        public decimal RemainingCoverageAmount { get; set; }

        public PolicyStatus PolicyStatus { get; set; }

        public InsureeEntity Insuree { get; set; }
            = null!;

        public PolicyPlanEntity PolicyPlan { get; set; }
            = null!; 

        public ICollection<ClaimEntity> Claims { get; set; }
            = new HashSet<ClaimEntity>();
    }
}