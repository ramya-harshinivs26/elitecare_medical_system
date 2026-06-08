using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;

namespace MedicalInsurance.Application.Validators;

public class StartClaimQueryValidator
    : AbstractValidator<StartClaimQueryDTO>
{
    public StartClaimQueryValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty();

        RuleFor(x => x.ReviewerUserId)
            .NotEmpty();

        RuleFor(x => x.QueryText)
            .NotEmpty()
            .MaximumLength(1000);
    }
}