using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class HospitalServiceTests
{
    private readonly Mock<IHospitalRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly HospitalService _service;

    public HospitalServiceTests()
    {
        _repoMock = new Mock<IHospitalRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new HospitalService(_repoMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task CreateHospitalAsync_ThrowsException_WhenRegistrationNumberExists()
    {
        var dto = new CreateHospitalDTO { RegistrationNumber = "H-1", Email = "a@b.com" };
        _repoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Hospital?)null);
        _repoMock.Setup(r => r.GetByRegistrationNumberAsync("H-1", It.IsAny<CancellationToken>())).ReturnsAsync(new Hospital());

        var action = async () => await _service.CreateHospitalAsync(dto, CancellationToken.None);

        await action.Should().ThrowAsync<Exception>().WithMessage("A hospital with this Registration Number is already registered.");
    }

    [Fact]
    public async Task CreateHospitalAsync_ThrowsException_WhenEmailExists()
    {
        var dto = new CreateHospitalDTO { RegistrationNumber = "H-1", Email = "a@b.com" };
        _repoMock.Setup(r => r.GetByRegistrationNumberAsync("H-1", It.IsAny<CancellationToken>())).ReturnsAsync((Hospital?)null);
        _repoMock.Setup(r => r.GetByEmailAsync("a@b.com", It.IsAny<CancellationToken>())).ReturnsAsync(new Hospital());

        var action = async () => await _service.CreateHospitalAsync(dto, CancellationToken.None);

        await action.Should().ThrowAsync<Exception>().WithMessage("A hospital with this email address is already registered.");
    }

    [Fact]
    public async Task CreateHospitalAsync_CreatesHospital_WhenValid()
    {
        var dto = new CreateHospitalDTO { RegistrationNumber = "H-1", Email = "a@b.com" };
        var hospital = new Hospital { RegistrationNumber = "H-1", HospitalCode = "HOSP-2026-000001" };
        var response = new HospitalResponseDTO { HospitalCode = "H-1" };
        
        _repoMock.Setup(r => r.GetByCodeAsync("H-1", It.IsAny<CancellationToken>())).ReturnsAsync((Hospital?)null);
        _repoMock.Setup(r => r.GetByEmailAsync("a@b.com", It.IsAny<CancellationToken>())).ReturnsAsync((Hospital?)null);
        _mapperMock.Setup(m => m.Map<Hospital>(dto)).Returns(hospital);
        _repoMock.Setup(r => r.AddAsync(hospital, It.IsAny<CancellationToken>())).ReturnsAsync(hospital);
        _mapperMock.Setup(m => m.Map<HospitalResponseDTO>(hospital)).Returns(response);

        var result = await _service.CreateHospitalAsync(dto, CancellationToken.None);

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetAllHospitalsAsync_ReturnsHospitals()
    {
        var hospitals = new List<Hospital> { new Hospital() };
        var dtos = new List<HospitalResponseDTO> { new HospitalResponseDTO() };
        
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(hospitals);
        _mapperMock.Setup(m => m.Map<IEnumerable<HospitalResponseDTO>>(hospitals)).Returns(dtos);

        var result = await _service.GetAllHospitalsAsync(CancellationToken.None);

        result.Should().BeEquivalentTo(dtos);
    }

    [Fact]
    public async Task GetHospitalByIdAsync_ThrowsException_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Hospital?)null);

        var action = async () => await _service.GetHospitalByIdAsync(1, CancellationToken.None);

        await action.Should().ThrowAsync<Exception>().WithMessage("Hospital not found.");
    }

    [Fact]
    public async Task UpdateHospitalAsync_ThrowsException_WhenNotFound()
    {
        var dto = new UpdateHospitalDTO { HospitalId = 1 };
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Hospital?)null);

        var action = async () => await _service.UpdateHospitalAsync(dto, CancellationToken.None);

        await action.Should().ThrowAsync<Exception>().WithMessage("Hospital not found.");
    }

    [Fact]
    public async Task UpdateHospitalAsync_UpdatesHospital_WhenFound()
    {
        var dto = new UpdateHospitalDTO { HospitalId = 1 };
        var hospital = new Hospital { HospitalId = 1 };
        var response = new HospitalResponseDTO { HospitalId = 1 };
        
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(hospital);
        _mapperMock.Setup(m => m.Map(dto, hospital)).Verifiable();
        _repoMock.Setup(r => r.UpdateAsync(hospital, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _mapperMock.Setup(m => m.Map<HospitalResponseDTO>(hospital)).Returns(response);

        var result = await _service.UpdateHospitalAsync(dto, CancellationToken.None);

        result.Should().BeEquivalentTo(response);
        _repoMock.Verify(r => r.UpdateAsync(hospital, It.IsAny<CancellationToken>()), Times.Once);
    }
}
