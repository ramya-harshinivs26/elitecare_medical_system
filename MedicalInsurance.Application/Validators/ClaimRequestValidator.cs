using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators
{
    public class CreateClaimRequestValidator
    : AbstractValidator<CreateClaimDTO>
    {
        public CreateClaimRequestValidator()
        {
            RuleFor(x => x.PolicyNumber)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.InsureeNumber)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.HospitalName)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.ClaimAmount)
                .GreaterThan(0);

            RuleFor(x => x.AdmissionDate)
                .LessThanOrEqualTo(x => x.DischargeDate)
                .WithMessage(
                    "Admission date cannot be greater than discharge date.");
        }
    }

}

