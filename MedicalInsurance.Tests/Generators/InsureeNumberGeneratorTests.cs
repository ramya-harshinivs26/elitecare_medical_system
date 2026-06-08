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
    public class InsureeNumberGeneratorTests
    {
        [Fact]
        public async Task GenerateAsync_Should_Return_Valid_Format()
        {
            var generator =
                new InsureeNumberGenerator(null);

            var result =
                await generator.GenerateAsync(
                    CancellationToken.None);

            result.Should()
                .MatchRegex(@"INS-\d{4}-\d{6}");
        }
    }
}