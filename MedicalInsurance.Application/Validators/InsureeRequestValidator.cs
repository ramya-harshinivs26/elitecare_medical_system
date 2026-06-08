using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators
{
    /// <summary>
    /// Validates the CreateInsureeDTO to ensure that all required fields are provided
    /// and meet specific criteria such as length, format, and logical conditions.
    /// </summary>
    public class InsureeRequestValidator
        : AbstractValidator<CreateInsureeDTO>
    {
        public InsureeRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.LastName)
                .MaximumLength(50);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MaximumLength(15);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.AddressLine1)
                .NotEmpty();

            RuleFor(x => x.City)
                .NotEmpty();

            RuleFor(x => x.State)
                .NotEmpty();

            RuleFor(x => x.Country)
                .NotEmpty();

            RuleFor(x => x.PostalCode)
                .NotEmpty();

            RuleFor(x => x.IdentityProofNumber)
                .NotEmpty();

            RuleFor(x => x.EmergencyContactName)
                .NotEmpty();

            RuleFor(x => x.EmergencyContactPhone)
                .NotEmpty();

            RuleFor(x => x.DateOfBirth)
                .Must(BeAtLeast18YearsOld)
                .WithMessage("Insuree must be at least 18 years old.");
        }

        private static bool BeAtLeast18YearsOld(DateTime dateOfBirth)
        {
            return dateOfBirth <= DateTime.Today.AddYears(-18);
        }
    }
}