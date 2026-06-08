using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Validators;

public class ApproveClaimValidator
    : AbstractValidator<ApproveClaimDTO>
{
    public ApproveClaimValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty();

        RuleFor(x => x.ApprovedAmount)
            .GreaterThan(0)
            .WithMessage("Approved amount must be greater than zero.");

        RuleFor(x => x.ReviewerUserId)
            .NotEmpty();

        RuleFor(x => x.Remarks)
            .MaximumLength(500);
    }
}