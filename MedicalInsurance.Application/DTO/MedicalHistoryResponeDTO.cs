using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.DTO
{

    public class MedicalHistoryResponseDTO
    {
        public int MedicalHistoryId { get; set; }

        public string InsureeNumber { get; set; } = string.Empty;

        public string DiagnosisType { get; set; } = string.Empty;

        public string DiseaseName { get; set; } = string.Empty;

        public DateTime DiagnosedDate { get; set; }

        public bool IsChronicDisease { get; set; }

        public bool IsUnderMedication { get; set; }

        public string? MedicationDetails { get; set; }

        public bool IsSurgeryPerformed { get; set; }

        public string? SurgeryDetails { get; set; }

        public DateTime? SurgeryDate { get; set; }

        public string? Allergies { get; set; }

        public string? FamilyMedicalHistory { get; set; }

        public string? DoctorRemarks { get; set; }
    }
}
