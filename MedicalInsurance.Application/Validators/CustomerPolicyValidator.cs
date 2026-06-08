using FluentValidation;
using Microsoft.Extensions.Localization;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Resources;

namespace MedicalInsurance.Application.Validators
{
    /// <summary>
    /// Validator for creating a customer policy, ensuring that all required fields 
    /// are provided and meet specified criteria such as length and date validation.
    /// </summary>
    public class CustomerPolicyValidator
        : AbstractValidator<CreateCustomerPolicyDTO>
    {
        public CustomerPolicyValidator(
            IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.InsureeNumber)
                .NotEmpty()
                .WithMessage(localizer["InsureeNumberRequired"])
                .MaximumLength(20)
                .WithMessage(localizer["InsureeNumberMaxLength"]);

            RuleFor(x => x.PolicyPlanId)
                .NotEmpty()
                .WithMessage(localizer["PolicyPlanIdRequired"])
                .MaximumLength(30)
                .WithMessage(localizer["PolicyPlanIdMaxLength"]);

            RuleFor(x => x.PolicyStartDate)
                .NotEmpty()
                .WithMessage(localizer["PolicyStartDateRequired"]);

            RuleFor(x => x.IsPremiumPaid)
                .NotNull()
                .WithMessage(localizer["PremiumPaymentStatusRequired"]);
        }
    }
}