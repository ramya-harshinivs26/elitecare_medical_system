using FluentAssertions;
using MedicalInsurance.API.Controllers;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace MedicalInsurance.Tests.Controllers;

public class InsureeControllerTests
{
    private readonly Mock<IInsureeService> _insureeServiceMock;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly InsureeController _controller;

    public InsureeControllerTests()
    {
        _insureeServiceMock = new Mock<IInsureeService>();
        var store = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        _controller = new InsureeController(_insureeServiceMock.Object, _userManagerMock.Object);
    }

    [Fact]
    public async Task CreateInsuree_ReturnsCreatedAtAction_OnSuccess()
    {
        var request = new CreateInsureeDTO();
        var response = new ApiResponse<InsureeResponseDTO>(true, "Success", new InsureeResponseDTO { InsureeNumber = "INS-1" });
        _insureeServiceMock.Setup(s => s.CreateInsureeAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.CreateInsuree(request, CancellationToken.None);

        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(InsureeController.GetInsureeByNumber));
        createdResult.RouteValues!["insureeNumber"].Should().Be("INS-1");
        createdResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreateInsuree_ReturnsBadRequest_OnFailure()
    {
        var request = new CreateInsureeDTO();
        var response = new ApiResponse<InsureeResponseDTO>(false, "Failed", null);
        _insureeServiceMock.Setup(s => s.CreateInsureeAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.CreateInsuree(request, CancellationToken.None);

        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetInsureeByNumber_ReturnsOk_OnSuccess()
    {
        var response = new ApiResponse<InsureeResponseDTO>(true, "Success", new InsureeResponseDTO { InsureeNumber = "INS-1" });
        _insureeServiceMock.Setup(s => s.GetInsureeByNumberAsync("INS-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetInsureeByNumber("INS-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetInsureeByNumber_ReturnsNotFound_OnFailure()
    {
        var response = new ApiResponse<InsureeResponseDTO>(false, "Not found", null);
        _insureeServiceMock.Setup(s => s.GetInsureeByNumberAsync("INS-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetInsureeByNumber("INS-1", CancellationToken.None);

        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task UpdateInsuree_ReturnsBadRequest_OnMismatch()
    {
        var request = new UpdateInsureeDTO { InsureeNumber = "INS-2" };

        var result = await _controller.UpdateInsuree("INS-1", request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateInsuree_ReturnsNotFound_WhenNotFound()
    {
        var request = new UpdateInsureeDTO { InsureeNumber = "INS-1" };
        var response = new ApiResponse<InsureeResponseDTO>(false, "Insuree not found.", null);
        _insureeServiceMock.Setup(s => s.UpdateInsureeAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.UpdateInsuree("INS-1", request, CancellationToken.None);

        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task UpdateInsuree_ReturnsBadRequest_OnOtherFailures()
    {
        var request = new UpdateInsureeDTO { InsureeNumber = "INS-1" };
        var response = new ApiResponse<InsureeResponseDTO>(false, "Validation error", null);
        _insureeServiceMock.Setup(s => s.UpdateInsureeAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.UpdateInsuree("INS-1", request, CancellationToken.None);

        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task UpdateInsuree_ReturnsOk_OnSuccess()
    {
        var request = new UpdateInsureeDTO { InsureeNumber = "INS-1" };
        var response = new ApiResponse<InsureeResponseDTO>(true, "Success", new InsureeResponseDTO());
        _insureeServiceMock.Setup(s => s.UpdateInsureeAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.UpdateInsuree("INS-1", request, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }
}
