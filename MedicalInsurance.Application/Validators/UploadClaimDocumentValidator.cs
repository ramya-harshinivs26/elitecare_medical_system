using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators;

public class UploadClaimDocumentValidator
    : AbstractValidator<UploadClaimDocumentDTO>
{
    public UploadClaimDocumentValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty();

        RuleFor(x => x.FileName)
            .NotEmpty();

        RuleFor(x => x.FilePath)
            .NotEmpty();
    }
}
