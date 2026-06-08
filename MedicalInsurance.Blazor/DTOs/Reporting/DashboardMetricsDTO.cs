namespace MedicalInsurance.Application.DTOs.Reporting;

public class DashboardMetricsDTO
{
    // ── Existing financial metrics (used by ClaimReviewDashboard) ──────────
    public int TotalClaimsSubmitted { get; set; }
    public int TotalClaimsApproved { get; set; }
    public int TotalClaimsPartiallyApproved { get; set; }
    public int TotalClaimsRejected { get; set; }
    public int TotalClaimsPending { get; set; }

    public decimal TotalSettlementAmount { get; set; }
    public decimal TotalApprovedAmount { get; set; }
    public decimal TotalPartiallyApprovedAmount { get; set; }
    public decimal TotalOutstandingAmount { get; set; }
    public decimal AverageSettlementAmount { get; set; }

    // ── Home Operations Dashboard — Business Overview ──────────────────────
    public int TotalInsurees { get; set; }
    public int ActivePolicies { get; set; }
    public int TotalClaims { get; set; }
    public int TotalHospitals { get; set; }
    public int TotalSettlements { get; set; }

    // ── Claims Lifecycle per ClaimStatus ───────────────────────────────────
    public int DraftClaims { get; set; }
    public int SubmittedClaims { get; set; }
    public int UnderReviewClaims { get; set; }
    public int QueryRaisedClaims { get; set; }
    public int ApprovedClaims { get; set; }
    public int PartiallyApprovedClaims { get; set; }
    public int RejectedClaims { get; set; }
    public int SettledClaims { get; set; }

    // ── Pending Actions ────────────────────────────────────────────────────
    public int PendingSettlements { get; set; }
}
