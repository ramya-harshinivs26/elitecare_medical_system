using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;

namespace MedicalInsurance.Application.Validators;

public class AssignClaimReviewValidator
    : AbstractValidator<AssignClaimReviewDTO>
{
    public AssignClaimReviewValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty()
            .WithMessage("Claim Number is required.");

        RuleFor(x => x.ReviewerUserId)
            .NotEmpty()
            .WithMessage("Reviewer User Id is required");

        RuleFor(x => x.AssignedByUserId)
            .NotEmpty()
            .WithMessage("Assigned By User Id must be greater than zero.");
    }
}