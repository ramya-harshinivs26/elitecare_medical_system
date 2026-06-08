using FluentValidation;
using Microsoft.Extensions.Localization;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Resources;

namespace MedicalInsurance.Application.Validators
{
    /// <summary>
    /// Validator for CreateInsureeDTO,
    /// ensuring that all required fields are provided and adhere to specified formats and constraints.
    /// </summary>
    public class InsureeValidator
        : AbstractValidator<CreateInsureeDTO>
    {
        public InsureeValidator(
            IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage(localizer["FirstNameRequired"])
                .MaximumLength(50)
                .WithMessage(localizer["FirstNameMaxLength"]);

            RuleFor(x => x.LastName)
                .MaximumLength(50)
                .WithMessage(localizer["LastNameMaxLength"]);

            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .WithMessage(localizer["DateOfBirthRequired"])
                .Must(BeAtLeast18YearsOld)
                .WithMessage(localizer["AgeValidation"]);

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage(localizer["InvalidGender"]);

            RuleFor(x => x.BloodGroup)
                .IsInEnum()
                .WithMessage(localizer["InvalidBloodGroup"]);

            RuleFor(x => x.MaritalStatus)
                .IsInEnum()
                .WithMessage(localizer["InvalidMaritalStatus"]);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(localizer["PhoneRequired"])
                .Matches(@"^[0-9]{10}$")
                .WithMessage(localizer["InvalidPhone"]);

            RuleFor(x => x.AlternatePhoneNumber)
                .Matches(@"^[0-9]{10}$")
                .When(x => !string.IsNullOrWhiteSpace(x.AlternatePhoneNumber))
                .WithMessage(localizer["InvalidAlternatePhone"]);

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(localizer["EmailRequired"])
                .EmailAddress()
                .WithMessage(localizer["InvalidEmail"]);

            RuleFor(x => x.AddressLine1)
                .NotEmpty()
                .WithMessage(localizer["AddressLine1Required"])
                .MaximumLength(100)
                .WithMessage(localizer["AddressLine1MaxLength"]);

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage(localizer["CityRequired"])
                .MaximumLength(50)
                .WithMessage(localizer["CityMaxLength"]);

            RuleFor(x => x.State)
                .NotEmpty()
                .WithMessage(localizer["StateRequired"])
                .MaximumLength(50)
                .WithMessage(localizer["StateMaxLength"]);

            RuleFor(x => x.Country)
                .NotEmpty()
                .WithMessage(localizer["CountryRequired"])
                .MaximumLength(50)
                .WithMessage(localizer["CountryMaxLength"]);

            RuleFor(x => x.PostalCode)
                .NotEmpty()
                .WithMessage(localizer["PostalCodeRequired"])
                .MaximumLength(10)
                .WithMessage(localizer["PostalCodeMaxLength"]);

            RuleFor(x => x.IdentityProofType)
                 .IsInEnum()
                .NotNull()
                .WithMessage(localizer["IdentityProofTypeRequired"]);

            RuleFor(x => x.IdentityProofNumber)
                .NotEmpty()
                .WithMessage(localizer["IdentityProofNumberRequired"])
                .MaximumLength(30)
                .WithMessage(localizer["IdentityProofNumberMaxLength"]);

            RuleFor(x => x.EmergencyContactName)
                .NotEmpty()
                .WithMessage(localizer["EmergencyContactNameRequired"])
                .MaximumLength(100)
                .WithMessage(localizer["EmergencyContactNameMaxLength"]);

            RuleFor(x => x.EmergencyContactRelationship)
                .NotEmpty()
                .IsInEnum()
                .WithMessage(localizer["EmergencyContactRelationshipRequired"]);
               

            RuleFor(x => x.EmergencyContactPhone)
                .NotEmpty()
                .WithMessage(localizer["EmergencyContactPhoneRequired"])
                .Matches(@"^[0-9]{10}$")
                .WithMessage(localizer["InvalidEmergencyContactPhone"]);
        }

        private static bool BeAtLeast18YearsOld(
            DateTime dateOfBirth)
        {
            return dateOfBirth <= DateTime.Today.AddYears(-18);
        }
    }
}