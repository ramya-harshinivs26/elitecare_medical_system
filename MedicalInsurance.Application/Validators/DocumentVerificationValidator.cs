using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators;

public class DocumentVerificationValidator
    : AbstractValidator<DocumentVerificationDTO>
{
    public DocumentVerificationValidator()
    {
        RuleFor(x => x.ClaimDocumentId)
            .GreaterThan(0);

        RuleFor(x => x.VerifiedByUserId)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Remarks)
            .MaximumLength(500);
    }
}
