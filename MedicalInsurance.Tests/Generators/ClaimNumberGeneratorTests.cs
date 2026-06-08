using FluentAssertions;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Tests.Services;

public class ClaimNumberGeneratorTests
{
    [Fact]
    public async Task Generate_Should_Return_Next_Number()
    {
        var repository =
            new Mock<IClaimRepository>();

        var logger =
            new Mock<ILogger<ClaimNumberGenerator>>();

        repository
            .Setup(x => x.GetLatestClaimAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                new ClaimEntity
                {
                    ClaimNumber =
                        "CLM-2026-000001"
                });

        var service =
            new ClaimNumberGenerator(
                repository.Object,
                logger.Object);

        var result =
            await service.GenerateAsync(
                CancellationToken.None);

        result.Should()
            .Be("CLM-2026-000002");
    }
}
