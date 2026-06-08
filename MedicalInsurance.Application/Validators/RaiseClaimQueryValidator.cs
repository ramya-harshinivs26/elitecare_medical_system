using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators;

public class RaiseClaimQueryValidator
    : AbstractValidator<RaiseClaimQueryDTO>
{
    public RaiseClaimQueryValidator()
    {
        RuleFor(x => x.ClaimNumber)
            .NotEmpty();

        RuleFor(x => x.RaisedByUserId)
            .NotEmpty()
            .MaximumLength(100);


        RuleFor(x => x.QueryText)
            .NotEmpty()
            .MaximumLength(1000);
    }
}
