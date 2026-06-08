using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Moq;
using Xunit;

namespace MedicalInsurance.Tests.Services
{
    public class PolicyServiceTests
    {
        private readonly Mock<IPolicyRepository> _repositoryMock;
        private readonly Mock<IPolicyNumberGenerator> _generatorMock;
        private readonly Mock<IWaitingPeriodCalculator> _calculatorMock;
        private readonly Mock<IMapper> _mapperMock;

        private readonly PolicyService _service;

        public PolicyServiceTests()
        {
            _repositoryMock = new Mock<IPolicyRepository>();
            _generatorMock = new Mock<IPolicyNumberGenerator>();
            _calculatorMock = new Mock<IWaitingPeriodCalculator>();
            _mapperMock = new Mock<IMapper>();

            _service = new PolicyService(
                _repositoryMock.Object,
                _generatorMock.Object,
                _calculatorMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task CreatePolicyAsync_Should_Create_Policy()
        {
            var request = new CreateCustomerPolicyDTO
            {
                InsureeNumber = "INS-2026-000001",
                PolicyPlanId = "PLAN001",
                PolicyStartDate = DateTime.Today
            };

            _repositoryMock
                .Setup(x => x.GetInsureeAsync(
                    request.InsureeNumber,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new InsureeEntity());

            _repositoryMock
                .Setup(x => x.GetPolicyPlanAsync(
                    request.PolicyPlanId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PolicyPlanEntity
                {
                    PolicyPlanId = "PLAN001",
                    PremiumAmount = 5000,
                    CoverageAmount = 100000,
                    WaitingPeriodMonths = 12
                });

            _mapperMock
                .Setup(x => x.Map<CustomerPolicyEntity>(request))
                .Returns(new CustomerPolicyEntity());

            _generatorMock
                .Setup(x => x.GenerateAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync("POL-PLAN001-2026-000001");

            _calculatorMock
                .Setup(x => x.Calculate(
                    It.IsAny<DateTime>(),
                    It.IsAny<int>()))
                .Returns(DateTime.Today.AddMonths(12));

            _mapperMock
                .Setup(x => x.Map<CustomerPolicyResponseDTO>(
                    It.IsAny<CustomerPolicyEntity>()))
                .Returns(new CustomerPolicyResponseDTO());

            var result =
                await _service.CreatePolicyAsync(
                    request,
                    CancellationToken.None);

            result.Success.Should().BeTrue();

            _repositoryMock.Verify(
                x => x.AddAsync(
                    It.IsAny<CustomerPolicyEntity>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task CreatePolicyAsync_Should_Fail_When_Insuree_Not_Found()
        {
            _repositoryMock
                .Setup(x => x.GetInsureeAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((InsureeEntity?)null);

            var result =
                await _service.CreatePolicyAsync(
                    new CreateCustomerPolicyDTO(),
                    CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Insuree not found.");
        }

        [Fact]
        public async Task CreatePolicyAsync_Should_Fail_When_Plan_Not_Found()
        {
            _repositoryMock
                .Setup(x => x.GetInsureeAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new InsureeEntity());

            _repositoryMock
                .Setup(x => x.GetPolicyPlanAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((PolicyPlanEntity?)null);

            var result =
                await _service.CreatePolicyAsync(
                    new CreateCustomerPolicyDTO(),
                    CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Policy plan not found.");
        }
    }
}