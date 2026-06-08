using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Entities
{
    public class PolicySubCategoryEntity : BaseEntity
    {
        public string PolicySubCategoryId { get; set; }
            = string.Empty;

        public string PolicyCategoryId { get; set; }
            = string.Empty;

        public string SubCategoryName { get; set; }
            = string.Empty;

        public string Description { get; set; }
            = string.Empty;

        public PolicyCategoryEntity PolicyCategory { get; set; }
            = null!;

        public ICollection<PolicyPlanEntity>
            PolicyPlans
        { get; set; }
                = new List<PolicyPlanEntity>();
    }
}