using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentAssertions;
using MedicalInsurance.Application.Services;

namespace MedicalInsurance.Tests.Validations;

public class CoverageValidationServiceTests
{
    [Fact]
    public void Coverage_Should_Be_Available()
    {
        var service =
            new CoverageValidationService();

        var result =
            service.HasCoverage(
                1000,
                5000);

        result.Should().BeTrue();
    }

    [Fact]
    public void Coverage_Should_Be_Unavailable()
    {
        var service =
            new CoverageValidationService();

        var result =
            service.HasCoverage(
                10000,
                5000);

        result.Should().BeFalse();
    }
}
