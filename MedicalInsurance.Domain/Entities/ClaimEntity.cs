using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsuranceClaim.Domain.Enums;

namespace MedicalInsurance.Domain.Entities;

public class ClaimEntity : BaseEntity
{

    public string ClaimNumber { get; set; } = string.Empty;

    public string PolicyNumber { get; set; } = string.Empty;

    public string InsureeNumber { get; set; } = string.Empty;

    public string HospitalName { get; set; } = string.Empty;

    public string HospitalRegistrationNumber { get; set; } = string.Empty;

    public DateTime AdmissionDate { get; set; }

    public DateTime DischargeDate { get; set; }

    public string Diagnosis { get; set; } = string.Empty;

    public string TreatmentDescription { get; set; } = string.Empty;

    public decimal ClaimAmount { get; set; }

    public ClaimType ClaimType { get; set; }

    public ClaimStatus ClaimStatus { get; set; }

    public DateTime? SubmissionDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public decimal CoverageAvailableAtClaimTime { get; set; }

    public string? Remarks { get; set; }

    public ICollection<ClaimDocument> ClaimDocuments { get; set; }
        = new HashSet<ClaimDocument>();
    public ICollection<ClaimReviewEntity> ClaimReviews { get; set; } = new HashSet<ClaimReviewEntity>();
    public ICollection<ClaimQueryEntity> ClaimQueries { get; set; } = new HashSet<ClaimQueryEntity>();
    public ICollection<ClaimStatusHistory> ClaimStatusHistories { get; set; } = new HashSet<ClaimStatusHistory>();

    public InsureeEntity Insuree { get; set; } = null!;
    public CustomerPolicyEntity CustomerPolicy { get; set; } = null!;
    public Hospital? Hospital { get; set; }
    public SettlementEntity? Settlement { get; set; }

    public int? HospitalId { get; set; }
    public int? HospitalUserId { get; set; }
    public string? ClaimCreatedBy { get; set; }
    public DateTime? ClaimCreatedDate { get; set; }
}