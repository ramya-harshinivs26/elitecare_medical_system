using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using FluentAssertions;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Moq;
using Xunit;

namespace MedicalInsurance.Tests.Generators
{
    public class PolicyNumberGeneratorTests
    {
        private readonly Mock<IPolicyRepository> _repositoryMock;

        public PolicyNumberGeneratorTests()
        {
            _repositoryMock = new Mock<IPolicyRepository>();
        }

        [Fact]
        public async Task GenerateAsync_Should_Return_Valid_Format_For_First_Policy()
        {
            _repositoryMock
                .Setup(x => x.GetLatestPolicyAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync((CustomerPolicyEntity)null);

            var generator = new PolicyNumberGenerator(_repositoryMock.Object);

            var result = await generator.GenerateAsync("PLAN001", CancellationToken.None);

            result.Should().StartWith("POL-PLAN001-");
            result.Should().EndWith("-000001");
        }

        [Fact]
        public async Task GenerateAsync_Should_Increment_Sequence_Correctly()
        {
            var latestPolicy = new CustomerPolicyEntity
            {
                PolicyNumber = "POL-PLAN001-2024-000005"
            };

            _repositoryMock
                .Setup(x => x.GetLatestPolicyAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(latestPolicy);

            var generator = new PolicyNumberGenerator(_repositoryMock.Object);

            var result = await generator.GenerateAsync("PLAN001", CancellationToken.None);

            result.Should().StartWith("POL-PLAN001-");
            result.Should().EndWith("-000006");
        }
    }
}