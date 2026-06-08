using AutoMapper;
using FluentAssertions;
using FluentValidation;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Resources;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Microsoft.Extensions.Localization;
using Moq;
using Xunit;
using FluentValidation.Results;

namespace MedicalInsurance.Tests.Services
{
    public class InsureeServiceTests
    {
        private readonly Mock<IInsureeRepository> _repositoryMock;
        private readonly Mock<IInsureeNumberGenerator> _generatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly InsureeService _service;
        private readonly Mock<IStringLocalizer<SharedResource>> _localizerMock;
        private readonly Mock<IValidator<CreateInsureeDTO>> _validatorMock;

        public InsureeServiceTests()
        {
            _repositoryMock = new Mock<IInsureeRepository>();
            _generatorMock = new Mock<IInsureeNumberGenerator>();
            _mapperMock = new Mock<IMapper>();
            _localizerMock = new Mock<IStringLocalizer<SharedResource>>();
            _validatorMock = new Mock<IValidator<CreateInsureeDTO>>();

            _service = new InsureeService(
                _repositoryMock.Object,
                _generatorMock.Object,
                _mapperMock.Object,
                _localizerMock.Object,
                 _validatorMock.Object);
        }

        [Fact]
        public async Task CreateInsureeAsync_Should_Create_Insuree()
        {
            var dto = new CreateInsureeDTO
            {
                FirstName = "Ramya",
                Email = "ramya@test.com",
                PhoneNumber = "9876543210",
                IdentityProofNumber = "123456789"
            };

            var entity = new InsureeEntity();

            var responseDto = new InsureeResponseDTO
            {
                InsureeNumber = "INS-2026-000001"
            };

            _repositoryMock
                .Setup(x => x.GetByEmailAsync(dto.Email))
                .ReturnsAsync((InsureeEntity?)null);

            _repositoryMock
                .Setup(x => x.GetByPhoneNumberAsync(dto.PhoneNumber))
                .ReturnsAsync((InsureeEntity?)null);

            _repositoryMock
                .Setup(x => x.GetByIdentityProofNumberAsync(dto.IdentityProofNumber))
                .ReturnsAsync((InsureeEntity?)null);

            _mapperMock
                .Setup(x => x.Map<InsureeEntity>(dto))
                .Returns(entity);

            _generatorMock
                .Setup(x => x.GenerateAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("INS-2026-000001");

            _mapperMock
                .Setup(x => x.Map<InsureeResponseDTO>(It.IsAny<InsureeEntity>()))
                .Returns(responseDto);
            _localizerMock
                   .Setup(x => x["InsureeCreatedSuccessfully"])
                   .Returns(new LocalizedString(
                      "InsureeCreatedSuccessfully",
                      "Insuree created successfully"));
            _validatorMock
               .Setup(x => x.ValidateAsync(
                  It.IsAny<CreateInsureeDTO>(),
               It.IsAny<CancellationToken>()))
              .ReturnsAsync(new ValidationResult());

            var result =
                await _service.CreateInsureeAsync(
                    dto,
                    CancellationToken.None);

            result.Success.Should().BeTrue();

            _repositoryMock.Verify(
                x => x.AddAsync(It.IsAny<InsureeEntity>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateInsureeAsync_Should_Fail_When_Email_Exists()
        {
            var dto = new CreateInsureeDTO
            {
                Email = "ramya@test.com"
            };

            _repositoryMock
                .Setup(x => x.GetByEmailAsync(dto.Email))
                .ReturnsAsync(new InsureeEntity());
            _validatorMock
                .Setup(x => x.ValidateAsync(
                       It.IsAny<CreateInsureeDTO>(),
                       It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new ValidationResult());

            var result =
                await _service.CreateInsureeAsync(
                    dto,
                    CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Email already exists.");
        }

        [Fact]
        public async Task GetInsureeByNumberAsync_Should_Return_Insuree()
        {
            var entity = new InsureeEntity
            {
                InsureeNumber = "INS-2026-000001"
            };

            _repositoryMock
                .Setup(x => x.GetByInsureeNumberAsync(
                    "INS-2026-000001"))
                .ReturnsAsync(entity);

            _mapperMock
                .Setup(x => x.Map<InsureeResponseDTO>(entity))
                .Returns(new InsureeResponseDTO
                {
                    InsureeNumber = entity.InsureeNumber
                });

            var result =
                await _service.GetInsureeByNumberAsync(
                    "INS-2026-000001",
                    CancellationToken.None);

            result.Success.Should().BeTrue();
        }

        [Fact]
        public async Task GetInsureeByNumberAsync_Should_Return_NotFound()
        {
            _repositoryMock
                .Setup(x => x.GetByInsureeNumberAsync(
                    It.IsAny<string>()))
                .ReturnsAsync((InsureeEntity?)null);

            var result =
                await _service.GetInsureeByNumberAsync(
                    "INVALID",
                    CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Insuree not found.");
        }
    }
}