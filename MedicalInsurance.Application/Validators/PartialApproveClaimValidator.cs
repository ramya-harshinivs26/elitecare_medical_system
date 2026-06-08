using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Validators;

public class PartialApproveClaimValidator
    : AbstractValidator<PartialApproveClaimDTO>
{
    public PartialApproveClaimValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty();

        RuleFor(x => x.ApprovedAmount)
            .GreaterThan(0);

        RuleFor(x => x.ReviewerUserId)
            .NotEmpty();

        RuleFor(x => x.Remarks)
            .NotEmpty()
            .MaximumLength(500);
    }
}
