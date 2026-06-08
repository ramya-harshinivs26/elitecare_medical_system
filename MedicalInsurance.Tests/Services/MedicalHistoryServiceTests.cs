using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class MedicalHistoryServiceTests
{
    private readonly Mock<IMedicalHistoryRepository> _repoMock;
    private readonly Mock<IInsureeRepository> _insureeRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IValidator<CreateMedicalHistoryDTO>> _validatorMock;
    private readonly MedicalHistoryService _service;

    public MedicalHistoryServiceTests()
    {
        _repoMock = new Mock<IMedicalHistoryRepository>();
        _insureeRepoMock = new Mock<IInsureeRepository>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IValidator<CreateMedicalHistoryDTO>>();

        _service = new MedicalHistoryService(
            _repoMock.Object,
            _insureeRepoMock.Object,
            _mapperMock.Object,
            _validatorMock.Object);
    }

    [Fact]
    public async Task CreateMedicalHistoryAsync_ReturnsFailure_WhenValidationFails()
    {
        var dto = new CreateMedicalHistoryDTO();
        var validationResult = new ValidationResult(new[] { new ValidationFailure("Diagnosis", "Error") });
        _validatorMock.Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>())).ReturnsAsync(validationResult);

        var result = await _service.CreateMedicalHistoryAsync(dto, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Be("Error");
    }

    [Fact]
    public async Task CreateMedicalHistoryAsync_ReturnsFailure_WhenInsureeNotFound()
    {
        var dto = new CreateMedicalHistoryDTO { InsureeNumber = "INS-1" };
        var validationResult = new ValidationResult();
        _validatorMock.Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>())).ReturnsAsync(validationResult);
        _insureeRepoMock.Setup(r => r.GetByInsureeNumberAsync("INS-1")).ReturnsAsync((InsureeEntity?)null);

        var result = await _service.CreateMedicalHistoryAsync(dto, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Be("Insuree not found.");
    }

    [Fact]
    public async Task CreateMedicalHistoryAsync_CreatesHistory_WhenValid()
    {
        var dto = new CreateMedicalHistoryDTO { InsureeNumber = "INS-1" };
        var validationResult = new ValidationResult();
        var insuree = new InsureeEntity { InsureeNumber = "INS-1" };
        var entity = new MedicalHistoryEntity { InsureeNumber = "INS-1" };
        var response = new MedicalHistoryResponseDTO { InsureeNumber = "INS-1" };
        
        _validatorMock.Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>())).ReturnsAsync(validationResult);
        _insureeRepoMock.Setup(r => r.GetByInsureeNumberAsync("INS-1")).ReturnsAsync(insuree);
        _mapperMock.Setup(m => m.Map<MedicalHistoryEntity>(dto)).Returns(entity);
        _repoMock.Setup(r => r.AddAsync(entity)).Returns(Task.CompletedTask);
        _mapperMock.Setup(m => m.Map<MedicalHistoryResponseDTO>(entity)).Returns(response);

        var result = await _service.CreateMedicalHistoryAsync(dto, CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().BeEquivalentTo(response);
        _repoMock.Verify(r => r.AddAsync(entity), Times.Once);
    }

    [Fact]
    public async Task GetMedicalHistoryByInsureeAsync_ReturnsFailure_WhenInsureeNotFound()
    {
        _insureeRepoMock.Setup(r => r.GetByInsureeNumberAsync("INS-1")).ReturnsAsync((InsureeEntity?)null);

        var result = await _service.GetMedicalHistoryByInsureeAsync("INS-1", CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Be("Insuree not found.");
    }

    [Fact]
    public async Task GetMedicalHistoryByInsureeAsync_ReturnsRecords_WhenFound()
    {
        var insuree = new InsureeEntity { InsureeNumber = "INS-1" };
        var records = new List<MedicalHistoryEntity> { new MedicalHistoryEntity() };
        var response = new List<MedicalHistoryResponseDTO> { new MedicalHistoryResponseDTO() };

        _insureeRepoMock.Setup(r => r.GetByInsureeNumberAsync("INS-1")).ReturnsAsync(insuree);
        _repoMock.Setup(r => r.GetByInsureeNumberAsync("INS-1")).ReturnsAsync(records);
        _mapperMock.Setup(m => m.Map<List<MedicalHistoryResponseDTO>>(records)).Returns(response);

        var result = await _service.GetMedicalHistoryByInsureeAsync("INS-1", CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetMedicalHistoryByIdAsync_ReturnsFailure_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((MedicalHistoryEntity?)null);

        var result = await _service.GetMedicalHistoryByIdAsync(1, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Message.Should().Be("Medical history not found.");
    }

    [Fact]
    public async Task GetMedicalHistoryByIdAsync_ReturnsRecord_WhenFound()
    {
        var record = new MedicalHistoryEntity { MedicalHistoryId = 1 };
        var response = new MedicalHistoryResponseDTO { MedicalHistoryId = 1 };

        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);
        _mapperMock.Setup(m => m.Map<MedicalHistoryResponseDTO>(record)).Returns(response);

        var result = await _service.GetMedicalHistoryByIdAsync(1, CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().BeEquivalentTo(response);
    }
}
