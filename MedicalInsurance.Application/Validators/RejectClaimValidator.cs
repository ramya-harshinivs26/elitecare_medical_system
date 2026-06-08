using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;

namespace MedicalInsurance.Application.Validators;

public class RejectClaimValidator
    : AbstractValidator<RejectClaimDTO>
{
    public RejectClaimValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty();

        RuleFor(x => x.ReviewerUserId)
            .NotEmpty();

        RuleFor(x => x.RejectionReason)
            .NotEmpty()
            .MaximumLength(500);
    }
}