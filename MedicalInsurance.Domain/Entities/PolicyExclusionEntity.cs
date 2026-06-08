using System;

namespace MedicalInsurance.Domain.Entities
{
    public class PolicyExclusionEntity : BaseEntity
    {
        public string PolicyExclusionId { get; set; } = string.Empty;

        public string PolicyPlanId { get; set; } = string.Empty;

        public string ExclusionName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public PolicyPlanEntity PolicyPlan { get; set; } = null!;
    }
}
