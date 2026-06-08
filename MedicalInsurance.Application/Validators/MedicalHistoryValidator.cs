using FluentValidation;
using MedicalInsurance.Application.DTO;

public class MedicalHistoryValidator
    : AbstractValidator<CreateMedicalHistoryDTO>
{
    public MedicalHistoryValidator()
    {
        RuleFor(x => x.InsureeNumber)
            .NotEmpty();

        RuleFor(x => x.DiagnosisType)
            .IsInEnum();

        RuleFor(x => x.DiseaseName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.DiagnosisDate)
            .LessThanOrEqualTo(DateTime.Today);

        RuleFor(x => x.MedicationDetails)
            .NotEmpty()
            .When(x => x.IsUnderMedication);

        RuleFor(x => x.SurgeryDetails)
            .NotEmpty()
            .When(x => x.IsSurgeryPerformed);

        RuleFor(x => x.SurgeryDate)
            .NotNull()
            .When(x => x.IsSurgeryPerformed);
    }
}