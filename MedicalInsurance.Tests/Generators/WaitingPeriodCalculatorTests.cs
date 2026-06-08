using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentAssertions;
using MedicalInsurance.Application.Services;
using Xunit;

namespace MedicalInsurance.Tests.Generators
{
    public class WaitingPeriodCalculatorTests
    {
        [Fact]
        public void Calculate_Should_Return_Correct_Date()
        {
            var calculator =
                new WaitingPeriodCalculator();

            var startDate =
                new DateTime(2026, 01, 01);

            var result =
                calculator.Calculate(
                    startDate,
                    12);

            result.Should()
                .Be(new DateTime(2027, 01, 01));
        }
    }
}