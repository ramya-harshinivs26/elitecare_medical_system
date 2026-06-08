using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation.TestHelper;
using Microsoft.Extensions.Localization;
using Moq;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Resources;
using MedicalInsurance.Application.Validators;
using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Tests.Validators
{
    public class CreateInsureeValidatorTests
    {
        private readonly InsureeValidator _validator;

        public CreateInsureeValidatorTests()
        {
            var localizer =
                new Mock<IStringLocalizer<SharedResource>>();

            localizer
                .Setup(x => x[It.IsAny<string>()])
                .Returns((string key) =>
                    new LocalizedString(key, key));

            _validator =
                new InsureeValidator(
                    localizer.Object);
        }

        [Fact]
        public void Should_Have_Error_When_FirstName_Is_Empty()
        {
            var model = GetValidModel();

            model.FirstName = string.Empty;

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.FirstName);
        }

        [Fact]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var model = GetValidModel();

            model.Email = "invalid-email";

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Phone_Is_Invalid()
        {
            var model = GetValidModel();

            model.PhoneNumber = "123";

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.PhoneNumber);
        }

        [Fact]
        public void Should_Have_Error_When_Age_Is_Less_Than_18()
        {
            var model = GetValidModel();

            model.DateOfBirth =
                DateTime.Today.AddYears(-10);

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.DateOfBirth);
        }

        [Fact]
        public void Should_Have_Error_When_IdentityProofNumber_Is_Empty()
        {
            var model = GetValidModel();

            model.IdentityProofNumber = string.Empty;

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.IdentityProofNumber);
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Model()
        {
            var model = GetValidModel();

            var result =
                _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }

        private static CreateInsureeDTO GetValidModel()
        {
            return new CreateInsureeDTO
            {
                FirstName = "Ramya",
                LastName = "Harshini",

                DateOfBirth =
                    DateTime.Today.AddYears(-25),

                Gender = Gender.Female,

                BloodGroup = BloodType.OPositive,

                MaritalStatus =
                    MaritalStatus.Single,

                PhoneNumber = "9876543210",

                AlternatePhoneNumber =
                    "9876543211",

                Email =
                    "ramya@test.com",

                AddressLine1 =
                    "Address Line 1",

                AddressLine2 =
                    "Address Line 2",

                City = "Chennai",

                State = "Tamil Nadu",

                PostalCode = "600001",

                Country = "India",

                IdentityProofType =
                    IdentityProofType.Aadhaar,

                IdentityProofNumber =
                    "123412341234",

                EmergencyContactName =
                    "Mother",

                EmergencyContactRelationship =
                    RelationshipType.Mother,

                EmergencyContactPhone =
                    "9999999999"
            };
        }
    }
}