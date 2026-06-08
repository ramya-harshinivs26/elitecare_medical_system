using FluentAssertions;
using MedicalInsurance.API.Controllers;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsuranceClaim.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace MedicalInsurance.Tests.Controllers;

public class ClaimsControllerTests
{
    private readonly Mock<IClaimService> _claimServiceMock;
    private readonly Mock<ILogger<ClaimsController>> _loggerMock;
    private readonly ClaimsController _controller;

    public ClaimsControllerTests()
    {
        _claimServiceMock = new Mock<IClaimService>();
        _loggerMock = new Mock<ILogger<ClaimsController>>();
        _controller = new ClaimsController(_claimServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateClaim_ReturnsOk_WithResult()
    {
        // Arrange
        var request = new CreateClaimDTO { PolicyNumber = "POL-1" };
        var response = new ApiResponse<ClaimResponseDTO>(true, "Success", new ClaimResponseDTO { ClaimNumber = "CLM-1" });
        
        _claimServiceMock.Setup(s => s.CreateClaimAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.CreateClaim(request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task SubmitClaim_ReturnsOk_WithResult()
    {
        var response = new ApiResponse<ClaimResponseDTO>(true, "Success", new ClaimResponseDTO { ClaimNumber = "CLM-1", ClaimStatus = ClaimStatus.Submitted });
        _claimServiceMock.Setup(s => s.SubmitClaimAsync("CLM-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.SubmitClaim("CLM-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetClaim_ReturnsOk_WithResult()
    {
        var response = new ApiResponse<ClaimResponseDTO>(true, "Success", new ClaimResponseDTO { ClaimNumber = "CLM-1" });
        _claimServiceMock.Setup(s => s.GetClaimByNumberAsync("CLM-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetClaim("CLM-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetByPolicy_ReturnsOk_WithResult()
    {
        var response = new ApiResponse<IReadOnlyList<ClaimResponseDTO>>(true, "Success", new List<ClaimResponseDTO>());
        _claimServiceMock.Setup(s => s.GetClaimsByPolicyAsync("POL-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetByPolicy("POL-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetByInsuree_ReturnsOk_WithResult()
    {
        var response = new ApiResponse<IReadOnlyList<ClaimResponseDTO>>(true, "Success", new List<ClaimResponseDTO>());
        _claimServiceMock.Setup(s => s.GetClaimsByInsureeAsync("INS-1", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetByInsuree("INS-1", CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPendingClaims_ReturnsOk_WithResult()
    {
        var response = new ApiResponse<IReadOnlyList<ClaimResponseDTO>>(true, "Success", new List<ClaimResponseDTO>());
        _claimServiceMock.Setup(s => s.GetPendingClaimsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetPendingClaims(CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetMyClaims_ReturnsOk_WithResult()
    {
        // Arrange
        var response = new ApiResponse<IReadOnlyList<ClaimResponseDTO>>(true, "Success", new List<ClaimResponseDTO>());
        _claimServiceMock.Setup(s => s.GetClaimsByCreatorAsync("testuser", It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[] {
            new Claim(ClaimTypes.Name, "testuser")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        // Act
        var result = await _controller.GetMyClaims(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetApprovedClaims_ReturnsOk_WithResult()
    {
        var response = new ApiResponse<IReadOnlyList<ClaimResponseDTO>>(true, "Success", new List<ClaimResponseDTO>());
        _claimServiceMock.Setup(s => s.GetApprovedClaimsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(response);

        var result = await _controller.GetApprovedClaims(CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(response);
    }
}
