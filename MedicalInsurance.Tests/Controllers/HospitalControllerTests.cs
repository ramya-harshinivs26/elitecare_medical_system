using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsuranceClaim.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace MedicalInsurance.Tests.Controllers;

public class HospitalControllerTests
{
    private readonly Mock<IHospitalService> _hospitalServiceMock;
    private readonly HospitalController _controller;

    public HospitalControllerTests()
    {
        _hospitalServiceMock = new Mock<IHospitalService>();
        _controller = new HospitalController(_hospitalServiceMock.Object);
    }

    [Fact]
    public async Task GetAllHospitals_ReturnsOk_WithResult()
    {
        var resultData = new List<HospitalResponseDTO>();
        _hospitalServiceMock.Setup(s => s.GetAllHospitalsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(resultData);

        var result = await _controller.GetAllHospitals(CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(resultData);
    }

    [Fact]
    public async Task GetHospitalById_ReturnsOk_WhenFound()
    {
        var resultData = new HospitalResponseDTO { HospitalId = 1 };
        _hospitalServiceMock.Setup(s => s.GetHospitalByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(resultData);

        var result = await _controller.GetHospitalById(1, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(resultData);
    }

    [Fact]
    public async Task GetHospitalById_ReturnsNotFound_OnException()
    {
        _hospitalServiceMock.Setup(s => s.GetHospitalByIdAsync(1, It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Not found"));

        var result = await _controller.GetHospitalById(1, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CreateHospital_ReturnsCreatedAtAction_OnSuccess()
    {
        var request = new CreateHospitalDTO();
        var response = new HospitalResponseDTO { HospitalId = 1 };
        _hospitalServiceMock.Setup(s => s.CreateHospitalAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.CreateHospital(request, CancellationToken.None);

        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(HospitalController.GetHospitalById));
        createdResult.RouteValues!["id"].Should().Be(1);
        createdResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreateHospital_ReturnsBadRequest_OnModelStateInvalid()
    {
        _controller.ModelState.AddModelError("Error", "Sample Error");
        var request = new CreateHospitalDTO();

        var result = await _controller.CreateHospital(request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CreateHospital_ReturnsBadRequest_OnException()
    {
        var request = new CreateHospitalDTO();
        _hospitalServiceMock.Setup(s => s.CreateHospitalAsync(request, It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Error"));

        var result = await _controller.CreateHospital(request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateHospital_ReturnsOk_OnSuccess()
    {
        var request = new UpdateHospitalDTO { HospitalId = 1 };
        var response = new HospitalResponseDTO { HospitalId = 1 };
        _hospitalServiceMock.Setup(s => s.UpdateHospitalAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.UpdateHospital(1, request, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task UpdateHospital_ReturnsBadRequest_OnIdMismatch()
    {
        var request = new UpdateHospitalDTO { HospitalId = 2 };

        var result = await _controller.UpdateHospital(1, request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateHospital_ReturnsBadRequest_OnException()
    {
        var request = new UpdateHospitalDTO { HospitalId = 1 };
        _hospitalServiceMock.Setup(s => s.UpdateHospitalAsync(request, It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Error"));

        var result = await _controller.UpdateHospital(1, request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
