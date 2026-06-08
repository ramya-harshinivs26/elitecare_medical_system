using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;

namespace MedicalInsurance.Application.Validators;

public class RespondClaimQueryValidator
    : AbstractValidator<RespondClaimQueryDTO>
{
    public RespondClaimQueryValidator()
    {
        RuleFor(x => x.ClaimQueryId)
            .GreaterThan(0);

        RuleFor(x => x.RespondedByUserId)
            .NotEmpty()
            .MaximumLength(450);

        RuleFor(x => x.ResponseText)
            .NotEmpty()
            .MaximumLength(1000);
    }
}