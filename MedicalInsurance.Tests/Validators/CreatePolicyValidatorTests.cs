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

namespace MedicalInsurance.Tests.Validators
{
    public class CreateCustomerPolicyValidatorTests
    {
        private readonly CustomerPolicyValidator
            _validator;

        public CreateCustomerPolicyValidatorTests()
        {
            var localizer =
                new Mock<IStringLocalizer<SharedResource>>();

            localizer
                .Setup(x => x[It.IsAny<string>()])
                .Returns((string key) =>
                    new LocalizedString(key, key));

            _validator =
                new CustomerPolicyValidator(
                    localizer.Object);
        }

        [Fact]
        public void Should_Have_Error_When_InsureeNumber_Is_Empty()
        {
            var model = GetValidModel();

            model.InsureeNumber = string.Empty;

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.InsureeNumber);
        }

        [Fact]
        public void Should_Have_Error_When_PolicyPlanId_Is_Empty()
        {
            var model = GetValidModel();

            model.PolicyPlanId = string.Empty;

            var result =
                _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(
                x => x.PolicyPlanId);
        }



        [Fact]
        public void Should_Not_Have_Error_For_Valid_Model()
        {
            var model = GetValidModel();

            var result =
                _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }

        private static CreateCustomerPolicyDTO
            GetValidModel()
        {
            return new CreateCustomerPolicyDTO
            {
                InsureeNumber =
                    "INS-2026-000001",

                PolicyPlanId =
                    "PLN-IND-BAS-GOL-001",

                PolicyStartDate =
                    DateTime.Today.AddDays(1),

                IsPremiumPaid = true
            };
        }
    }
}