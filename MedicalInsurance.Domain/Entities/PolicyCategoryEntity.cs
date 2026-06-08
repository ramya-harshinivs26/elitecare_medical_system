namespace MedicalInsurance.Domain.Entities
{
    /// <summary>
    /// Stores the policy categories of the policies available
    /// </summary>
    public class PolicyCategoryEntity : BaseEntity
    {
        public string PolicyCategoryId { get; set; }
            = string.Empty;

        public string CategoryName { get; set; }
            = string.Empty;

        public string Description { get; set; }
            = string.Empty;

        public ICollection<PolicySubCategoryEntity>
            PolicySubCategories
        { get; set; }
                = new List<PolicySubCategoryEntity>();

        public ICollection<PolicyPlanEntity>
            PolicyPlans
        { get; set; }
                = new List<PolicyPlanEntity>();
    }
}