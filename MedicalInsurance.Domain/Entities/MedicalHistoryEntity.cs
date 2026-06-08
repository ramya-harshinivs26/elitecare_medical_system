using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Domain.Entities;
/// <summary>
/// Stores medical history details of the insuree
/// </summary>
public class MedicalHistoryEntity : BaseEntity
{
    public int MedicalHistoryId { get; set; }

    public string InsureeNumber { get; set; } = string.Empty;

    public DiagnosisType DiagnosisType { get; set; }

    public string DiseaseName { get; set; } = string.Empty;


    public DateTime DiagnosisDate { get; set; }

    public bool IsChronicDisease { get; set; }

    public bool IsUnderMedication { get; set; }

    public string? MedicationDetails { get; set; }

    public bool IsSurgeryPerformed { get; set; }

    public string? SurgeryDetails { get; set; }

    public DateTime? SurgeryDate { get; set; }

    public string? Allergies { get; set; }

    public string? FamilyMedicalHistory { get; set; }

    public string? DoctorRemarks { get; set; }

    public InsureeEntity? Insuree { get; set; }
}