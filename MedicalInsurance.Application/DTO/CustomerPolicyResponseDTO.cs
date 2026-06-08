using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.DTO
{
    public class CustomerPolicyResponseDTO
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

        public bool IsPremiumPaid { get; set; }

        public decimal CoverageAmount { get; set; }

        public decimal RemainingCoverageAmount { get; set; }

        public decimal CoPayPercentage { get; set; }

        public decimal DeductibleAmount { get; set; }

        public string PolicyStatus { get; set; }
            = string.Empty;
    }
}