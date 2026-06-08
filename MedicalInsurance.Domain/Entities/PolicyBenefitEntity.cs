using System;

namespace MedicalInsurance.Domain.Entities
{
    public class PolicyBenefitEntity : BaseEntity
    {
        public string PolicyBenefitId { get; set; } = string.Empty;

        public string PolicyPlanId { get; set; } = string.Empty;

        public string BenefitName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public PolicyPlanEntity PolicyPlan { get; set; } = null!;
    }
}
