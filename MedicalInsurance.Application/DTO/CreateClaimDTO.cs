using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Application.DTO
{
    public class CreateClaimDTO
    {
        public string PolicyNumber { get; set; }
            = string.Empty;

        public string InsureeNumber { get; set; }
            = string.Empty;

        public string HospitalName { get; set; }
            = string.Empty;

        public string HospitalCode { get; set; }
            = string.Empty;

        public DateTime AdmissionDate { get; set; }

        public DateTime DischargeDate { get; set; }

        public string Diagnosis { get; set; }
            = string.Empty;

        public string TreatmentDescription { get; set; }
            = string.Empty;

        public decimal ClaimAmount { get; set; }

        public ClaimType ClaimType { get; set; }

        public string Remarks { get; set; }
            = string.Empty;
    }
}