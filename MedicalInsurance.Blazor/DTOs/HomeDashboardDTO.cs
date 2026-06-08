namespace MedicalInsurance.Blazor.DTOs
{
    public class HomeDashboardDTO
    {
        public int TotalInsurees { get; set; }

        public int ActivePolicies { get; set; }

        public int SettlementsCompleted { get; set; }

        public int TotalClaimsSubmitted { get; set; }

        public int TotalClaimsApproved { get; set; }

        public int TotalClaimsPartiallyApproved { get; set; }

        public int TotalClaimsRejected { get; set; }

        public int TotalClaimsPending { get; set; }

        public decimal TotalSettlementAmount { get; set; }

        public decimal TotalApprovedAmount { get; set; }

        public decimal TotalOutstandingAmount { get; set; }

        public decimal AverageSettlementAmount { get; set; }
    }
}
