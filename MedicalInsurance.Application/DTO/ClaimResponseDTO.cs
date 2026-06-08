using MedicalInsuranceClaim.Domain.Enums;

namespace MedicalInsurance.Application.DTO
{
    public class ClaimResponseDTO
    {
        public string ClaimNumber { get; set; }
            = string.Empty;

        public string PolicyNumber { get; set; }
            = string.Empty;

        public string InsureeNumber { get; set; }
            = string.Empty;

        public decimal ClaimAmount { get; set; }

        public ClaimStatus ClaimStatus { get; set; }

        public DateTime? SubmissionDate { get; set; }
        public DateTime ClaimDate { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public string HospitalCode { get; set; } = string.Empty;
    }
}