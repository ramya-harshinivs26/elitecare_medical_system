using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentAssertions;
using MedicalInsurance.Application.Services;

namespace MedicalInsurance.Tests.Validations;

public class WaitingPeriodValidationServiceTests
{
    [Fact]
    public void WaitingPeriod_Should_Return_True()
    {
        var service =
            new WaitingPeriodValidationService();

        var result =
            service.IsWaitingPeriodCompleted(
                DateTime.UtcNow.AddDays(-10));

        result.Should().BeTrue();
    }

    [Fact]
    public void WaitingPeriod_Should_Return_False()
    {
        var service =
            new WaitingPeriodValidationService();

        var result =
            service.IsWaitingPeriodCompleted(
                DateTime.UtcNow.AddDays(10));

        result.Should().BeFalse();
    }
}
