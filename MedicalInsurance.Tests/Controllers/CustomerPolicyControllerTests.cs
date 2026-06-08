using FluentAssertions;
using MedicalInsurance.API.Controllers;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace MedicalInsurance.Tests.Controllers;

public class CustomerPolicyControllerTests
{
    private readonly Mock<IPolicyService> _policyServiceMock;
    private readonly CustomerPolicyController _controller;

    public CustomerPolicyControllerTests()
    {
        _policyServiceMock = new Mock<IPolicyService>();
        _controller = new CustomerPolicyController(_policyServiceMock.Object);
    }

    [Fact]
    public async Task CreatePolicy_ReturnsCreatedAtAction_OnSuccess()
    {
        var request = new CreateCustomerPolicyDTO();
        var response = new ApiResponse<CustomerPolicyResponseDTO>(true, "Success", new CustomerPolicyResponseDTO { PolicyNumber = "POL-1" });
        _policyServiceMock.Setup(s => s.CreatePolicyAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.CreatePolicy(request, CancellationToken.None);

        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(CustomerPolicyController.GetPolicyByNumber));
        createdResult.RouteValues!["policyNumber"].Should().Be("POL-1");
        createdResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreatePolicy_ReturnsBadRequest_OnFailure()
    {
        var request = new CreateCustomerPolicyDTO();
        var response = new ApiResponse<CustomerPolicyResponseDTO>(false, "Failed", null);
        _policyServiceMock.Setup(s => s.CreatePolicyAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.CreatePolicy(request, CancellationToken.None);

        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPolicyByNumber_ReturnsOk_OnSuccess()
    {
        var response = new ApiResponse<CustomerPolicyResponseDTO>(true, "Success", new CustomerPolicyResponseDTO { PolicyNumber = "POL-1" });
        _policyServiceMock.Setup(s => s.GetPolicyByNumberAsync("POL-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetPolicyByNumber("POL-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPolicyByNumber_ReturnsNotFound_OnFailure()
    {
        var response = new ApiResponse<CustomerPolicyResponseDTO>(false, "Not found", null);
        _policyServiceMock.Setup(s => s.GetPolicyByNumberAsync("POL-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetPolicyByNumber("POL-1", CancellationToken.None);

        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPoliciesByInsuree_ReturnsOk_WhenDataExists()
    {
        var response = new ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>(true, "Success", new List<CustomerPolicyResponseDTO> { new CustomerPolicyResponseDTO() });
        _policyServiceMock.Setup(s => s.GetPoliciesByInsureeAsync("INS-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetPoliciesByInsuree("INS-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPoliciesByInsuree_ReturnsNotFound_WhenNoData()
    {
        var response = new ApiResponse<IEnumerable<CustomerPolicyResponseDTO>>(true, "Success", new List<CustomerPolicyResponseDTO>());
        _policyServiceMock.Setup(s => s.GetPoliciesByInsureeAsync("INS-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetPoliciesByInsuree("INS-1", CancellationToken.None);

        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().BeEquivalentTo(response);
    }
}
