using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators
{
    public class ClaimValidator
        : AbstractValidator<CreateClaimDTO>
    {
        public ClaimValidator()
        {
            RuleFor(x => x.PolicyNumber)
                .NotEmpty();

            RuleFor(x => x.InsureeNumber)
                .NotEmpty();

            RuleFor(x => x.HospitalName)
                .NotEmpty();

            RuleFor(x => x.ClaimAmount)
                .GreaterThan(0);

            RuleFor(x => x.AdmissionDate)
                .LessThanOrEqualTo(
                    x => x.DischargeDate);
        }
    }
}