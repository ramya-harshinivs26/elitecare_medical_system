using FluentValidation;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Validators
{
    /// <summary>
    /// FluentValidation rules for creating a hospital.
    /// HospitalCode is excluded — it is auto-generated server-side.
    /// </summary>
    public class CreateHospitalValidator : AbstractValidator<CreateHospitalDTO>
    {
        public CreateHospitalValidator()
        {
            RuleFor(x => x.HospitalName)
                .NotEmpty().WithMessage("Hospital Name is required.")
                .MaximumLength(200).WithMessage("Hospital Name cannot exceed 200 characters.");

            RuleFor(x => x.RegistrationNumber)
                .NotEmpty().WithMessage("Registration Number is required.")
                .MaximumLength(100).WithMessage("Registration Number cannot exceed 100 characters.")
                .Matches(@"^[A-Z]{2,4}-\d{4,10}$")
                .WithMessage("Registration Number must follow the format: 2-4 uppercase letters, a dash, and 4-10 digits (e.g. MH-12345 or GOVT-987654).");

            RuleFor(x => x.ContactPerson)
                .NotEmpty().WithMessage("Contact Person is required.")
                .MaximumLength(100).WithMessage("Contact Person cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z\s.'-]+$").WithMessage("Contact Person name contains invalid characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone Number is required.")
                .MaximumLength(20).WithMessage("Phone Number cannot exceed 20 characters.")
                .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Phone Number must be 7-15 digits, optionally starting with +.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.")
                .MaximumLength(150).WithMessage("Email cannot exceed 150 characters.");

            RuleFor(x => x.AddressLine1)
                .NotEmpty().WithMessage("Address Line 1 is required.")
                .MaximumLength(200).WithMessage("Address Line 1 cannot exceed 200 characters.");

            RuleFor(x => x.AddressLine2)
                .MaximumLength(200).WithMessage("Address Line 2 cannot exceed 200 characters.")
                .When(x => !string.IsNullOrEmpty(x.AddressLine2));

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

            RuleFor(x => x.State)
                .NotEmpty().WithMessage("State is required.")
                .MaximumLength(100).WithMessage("State cannot exceed 100 characters.");

            RuleFor(x => x.PostalCode)
                .NotEmpty().WithMessage("Postal Code is required.")
                .MaximumLength(20).WithMessage("Postal Code cannot exceed 20 characters.")
                .Matches(@"^[A-Za-z0-9\s-]{3,10}$").WithMessage("Postal Code is invalid.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");
        }
    }
}
