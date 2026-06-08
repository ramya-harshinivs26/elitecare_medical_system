using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Exceptions;
using MedicalInsuranceClaim.Domain.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace MedicalInsurance.Tests.Services;

/// <summary>
/// Unit tests for <see cref="ClaimService"/>, covering all public methods
/// under various conditions to achieve 100% code coverage.
/// </summary>
public class ClaimServiceTests
{
    private readonly Mock<IClaimRepository> _claimRepositoryMock;
    private readonly Mock<IClaimDocumentRepository> _claimDocumentRepositoryMock;
    private readonly Mock<IClaimValidationService> _claimValidationServiceMock;
    private readonly Mock<IClaimNumberGenerator> _claimNumberGeneratorMock;
    private readonly Mock<IPolicyRepository> _policyRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ClaimService>> _loggerMock;
    private readonly ClaimService _sut;

    /// <summary>
    /// Initialises mocks and constructs the <see cref="ClaimService"/> system-under-test.
    /// </summary>
    public ClaimServiceTests()
    {
        _claimRepositoryMock = new Mock<IClaimRepository>();
        _claimDocumentRepositoryMock = new Mock<IClaimDocumentRepository>();
        _claimValidationServiceMock = new Mock<IClaimValidationService>();
        _claimNumberGeneratorMock = new Mock<IClaimNumberGenerator>();
        _policyRepositoryMock = new Mock<IPolicyRepository>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ClaimService>>();

        _sut = new ClaimService(
            _claimRepositoryMock.Object,
            _claimDocumentRepositoryMock.Object,
            _claimValidationServiceMock.Object,
            _claimNumberGeneratorMock.Object,
            _policyRepositoryMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // CreateClaimAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.CreateClaimAsync"/> calls the validation
    /// service before any other operation.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_ValidRequest_CallsValidationService()
    {
        // Arrange
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity { ClaimNumber = "CLM-001" };
        var responseDTO = new ClaimResponseDTO { ClaimNumber = "CLM-001" };

        _claimValidationServiceMock
            .Setup(v => v.ValidateClaimCreationAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _claimNumberGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync("CLM-001");

        _mapperMock
            .Setup(m => m.Map<ClaimEntity>(request))
            .Returns(claimEntity);

        _policyRepositoryMock
            .Setup(p => p.GetByPolicyNumberAsync(request.PolicyNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerPolicyEntity?)null);

        _mapperMock
            .Setup(m => m.Map<ClaimResponseDTO>(claimEntity))
            .Returns(responseDTO);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        _claimValidationServiceMock.Verify(
            v => v.ValidateClaimCreationAsync(request, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.CreateClaimAsync"/> generates a claim number
    /// and assigns it to the new entity.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_ValidRequest_GeneratesClaimNumber()
    {
        // Arrange
        const string expectedClaimNumber = "CLM-20240101-001";
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var responseDTO = new ClaimResponseDTO { ClaimNumber = expectedClaimNumber };

        SetupHappyPathMocks(request, claimEntity, responseDTO, expectedClaimNumber);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        _claimNumberGeneratorMock.Verify(
            g => g.GenerateAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        claimEntity.ClaimNumber.Should().Be(expectedClaimNumber);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.CreateClaimAsync"/> sets the claim status
    /// to <see cref="ClaimStatus.Draft"/> upon creation.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_ValidRequest_SetsStatusToDraft()
    {
        // Arrange
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var responseDTO = new ClaimResponseDTO();

        SetupHappyPathMocks(request, claimEntity, responseDTO);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        claimEntity.ClaimStatus.Should().Be(ClaimStatus.Draft);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.CreateClaimAsync"/> sets <c>IsActive = true</c>
    /// and clears the <c>SubmissionDate</c>.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_ValidRequest_SetsIsActiveAndClearsSubmissionDate()
    {
        // Arrange
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var responseDTO = new ClaimResponseDTO();

        SetupHappyPathMocks(request, claimEntity, responseDTO);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        claimEntity.IsActive.Should().BeTrue();
        claimEntity.SubmissionDate.Should().BeNull();
    }

    /// <summary>
    /// Verifies that when a policy is found, the claim's coverage amount is populated
    /// from <c>RemainingCoverageAmount</c> on the policy.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_PolicyFound_SetsCoverageAvailableAtClaimTime()
    {
        // Arrange
        const decimal expectedCoverage = 50000m;
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var policy = new CustomerPolicyEntity { RemainingCoverageAmount = expectedCoverage };
        var responseDTO = new ClaimResponseDTO();

        _claimValidationServiceMock
            .Setup(v => v.ValidateClaimCreationAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _claimNumberGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync("CLM-001");
        _mapperMock.Setup(m => m.Map<ClaimEntity>(request)).Returns(claimEntity);
        _policyRepositoryMock
            .Setup(p => p.GetByPolicyNumberAsync(request.PolicyNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(policy);
        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claimEntity)).Returns(responseDTO);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        claimEntity.CoverageAvailableAtClaimTime.Should().Be(expectedCoverage);
    }

    /// <summary>
    /// Verifies that when no policy is found, the coverage amount remains unchanged (0).
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_PolicyNotFound_DoesNotSetCoverageAmount()
    {
        // Arrange
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var responseDTO = new ClaimResponseDTO();

        _claimValidationServiceMock
            .Setup(v => v.ValidateClaimCreationAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _claimNumberGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync("CLM-001");
        _mapperMock.Setup(m => m.Map<ClaimEntity>(request)).Returns(claimEntity);
        _policyRepositoryMock
            .Setup(p => p.GetByPolicyNumberAsync(request.PolicyNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerPolicyEntity?)null);
        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claimEntity)).Returns(responseDTO);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        claimEntity.CoverageAvailableAtClaimTime.Should().Be(0m);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.CreateClaimAsync"/> saves the entity to
    /// the repository exactly once.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_ValidRequest_SavesClaimToRepository()
    {
        // Arrange
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var responseDTO = new ClaimResponseDTO();

        SetupHappyPathMocks(request, claimEntity, responseDTO);

        // Act
        await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        _claimRepositoryMock.Verify(
            r => r.AddAsync(claimEntity, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.CreateClaimAsync"/> returns a successful
    /// <see cref="ApiResponse{T}"/> containing the mapped DTO.
    /// </summary>
    [Fact]
    public async Task CreateClaimAsync_ValidRequest_ReturnsSuccessResponse()
    {
        // Arrange
        var request = BuildCreateClaimDTO();
        var claimEntity = new ClaimEntity();
        var responseDTO = new ClaimResponseDTO { ClaimNumber = "CLM-001" };

        SetupHappyPathMocks(request, claimEntity, responseDTO);

        // Act
        var result = await _sut.CreateClaimAsync(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().BeSameAs(responseDTO);
        result.Message.Should().Be("Claim created successfully.");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // SubmitClaimAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the claim is not found.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ClaimNotFound_ThrowsBusinessException()
    {
        // Arrange
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync("CLM-999", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ClaimEntity?)null);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync("CLM-999", CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Claim not found.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the claim is not in Draft status.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ClaimNotInDraftStatus_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Submitted);
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Only draft claims can be submitted.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the hospital name is missing.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_HospitalNameMissing_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, hospitalName: "");
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Hospital name is required.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the hospital name is whitespace.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_HospitalNameWhitespace_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, hospitalName: "   ");
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Hospital name is required.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the diagnosis is missing.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_DiagnosisMissing_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, diagnosis: "");
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Diagnosis is required.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the claim amount is zero.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ClaimAmountIsZero_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, claimAmount: 0);
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Claim amount must be greater than zero.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when the claim amount is negative.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ClaimAmountIsNegative_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, claimAmount: -100);
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Claim amount must be greater than zero.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> throws a
    /// <see cref="BusinessException"/> when no documents have been uploaded.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_NoDocumentsUploaded_ThrowsBusinessException()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, claimAmount: 1000);
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);
        _claimDocumentRepositoryMock
            .Setup(d => d.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ClaimDocument>());

        // Act
        Func<Task> act = () => _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("At least one document must be uploaded before submission.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> transitions the claim
    /// status to <see cref="ClaimStatus.Submitted"/> and updates the repository.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ValidDraftClaim_SetsStatusToSubmitted()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, claimAmount: 5000);
        var document = new ClaimDocument();
        var responseDTO = new ClaimResponseDTO { ClaimNumber = claim.ClaimNumber };

        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);
        _claimDocumentRepositoryMock
            .Setup(d => d.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ClaimDocument> { document });
        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claim)).Returns(responseDTO);

        // Act
        await _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        claim.ClaimStatus.Should().Be(ClaimStatus.Submitted);
        claim.SubmissionDate.Should().NotBeNull();
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> calls
    /// <c>UpdateAsync</c> on the repository once after a successful submission.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ValidDraftClaim_CallsRepositoryUpdate()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, claimAmount: 5000);
        var document = new ClaimDocument();
        var responseDTO = new ClaimResponseDTO();

        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);
        _claimDocumentRepositoryMock
            .Setup(d => d.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ClaimDocument> { document });
        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claim)).Returns(responseDTO);

        // Act
        await _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        _claimRepositoryMock.Verify(
            r => r.UpdateAsync(claim, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.SubmitClaimAsync"/> returns a successful
    /// <see cref="ApiResponse{T}"/> with the mapped claim DTO.
    /// </summary>
    [Fact]
    public async Task SubmitClaimAsync_ValidDraftClaim_ReturnsSuccessResponse()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft, claimAmount: 5000);
        var document = new ClaimDocument();
        var responseDTO = new ClaimResponseDTO { ClaimNumber = claim.ClaimNumber };

        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);
        _claimDocumentRepositoryMock
            .Setup(d => d.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ClaimDocument> { document });
        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claim)).Returns(responseDTO);

        // Act
        var result = await _sut.SubmitClaimAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Claim submitted successfully.");
        result.Data.Should().BeSameAs(responseDTO);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GetClaimByNumberAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimByNumberAsync"/> throws a
    /// <see cref="BusinessException"/> when the claim is not found.
    /// </summary>
    [Fact]
    public async Task GetClaimByNumberAsync_ClaimNotFound_ThrowsBusinessException()
    {
        // Arrange
        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync("UNKNOWN", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ClaimEntity?)null);

        // Act
        Func<Task> act = () => _sut.GetClaimByNumberAsync("UNKNOWN", CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Claim not found.");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimByNumberAsync"/> returns a successful
    /// response with the mapped DTO when the claim exists.
    /// </summary>
    [Fact]
    public async Task GetClaimByNumberAsync_ClaimFound_ReturnsSuccessResponse()
    {
        // Arrange
        var claim = BuildClaimEntity(ClaimStatus.Draft);
        var responseDTO = new ClaimResponseDTO { ClaimNumber = claim.ClaimNumber };

        _claimRepositoryMock
            .Setup(r => r.GetByClaimNumberAsync(claim.ClaimNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);
        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claim)).Returns(responseDTO);

        // Act
        var result = await _sut.GetClaimByNumberAsync(claim.ClaimNumber, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Claim retrieved successfully.");
        result.Data.Should().BeSameAs(responseDTO);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GetClaimsByPolicyAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimsByPolicyAsync"/> returns a mapped
    /// list of claims for the given policy number.
    /// </summary>
    [Fact]
    public async Task GetClaimsByPolicyAsync_ValidPolicyNumber_ReturnsMappedList()
    {
        // Arrange
        const string policyNumber = "POL-001";
        var claims = new List<ClaimEntity> { BuildClaimEntity(ClaimStatus.Draft) };
        var responseDTOs = new List<ClaimResponseDTO> { new ClaimResponseDTO() };

        _claimRepositoryMock
            .Setup(r => r.GetByPolicyNumberAsync(policyNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claims);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(claims))
            .Returns(responseDTOs);

        // Act
        var result = await _sut.GetClaimsByPolicyAsync(policyNumber, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Claims retrieved successfully.");
        result.Data.Should().BeSameAs(responseDTOs);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimsByPolicyAsync"/> returns an empty
    /// mapped list when no claims exist for the policy.
    /// </summary>
    [Fact]
    public async Task GetClaimsByPolicyAsync_NoClaims_ReturnsEmptyMappedList()
    {
        // Arrange
        const string policyNumber = "POL-EMPTY";
        var emptyList = new List<ClaimEntity>();
        var emptyDTOs = new List<ClaimResponseDTO>();

        _claimRepositoryMock
            .Setup(r => r.GetByPolicyNumberAsync(policyNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(emptyList))
            .Returns(emptyDTOs);

        // Act
        var result = await _sut.GetClaimsByPolicyAsync(policyNumber, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeSameAs(emptyDTOs);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GetClaimsByInsureeAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimsByInsureeAsync"/> returns a mapped
    /// list of claims for the given insuree number.
    /// </summary>
    [Fact]
    public async Task GetClaimsByInsureeAsync_ValidInsureeNumber_ReturnsMappedList()
    {
        // Arrange
        const string insureeNumber = "INS-001";
        var claims = new List<ClaimEntity> { BuildClaimEntity(ClaimStatus.Submitted) };
        var responseDTOs = new List<ClaimResponseDTO> { new ClaimResponseDTO() };

        _claimRepositoryMock
            .Setup(r => r.GetByInsureeNumberAsync(insureeNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claims);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(claims))
            .Returns(responseDTOs);

        // Act
        var result = await _sut.GetClaimsByInsureeAsync(insureeNumber, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Claims retrieved successfully.");
        result.Data.Should().BeSameAs(responseDTOs);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimsByInsureeAsync"/> returns an empty
    /// mapped list when no claims exist for the insuree.
    /// </summary>
    [Fact]
    public async Task GetClaimsByInsureeAsync_NoClaims_ReturnsEmptyMappedList()
    {
        // Arrange
        const string insureeNumber = "INS-EMPTY";
        var emptyList = new List<ClaimEntity>();
        var emptyDTOs = new List<ClaimResponseDTO>();

        _claimRepositoryMock
            .Setup(r => r.GetByInsureeNumberAsync(insureeNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(emptyList))
            .Returns(emptyDTOs);

        // Act
        var result = await _sut.GetClaimsByInsureeAsync(insureeNumber, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeSameAs(emptyDTOs);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GetPendingClaimsAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetPendingClaimsAsync"/> delegates to the
    /// repository and returns the mapped list.
    /// </summary>
    [Fact]
    public async Task GetPendingClaimsAsync_HasPendingClaims_ReturnsMappedList()
    {
        // Arrange
        var claims = new List<ClaimEntity> { BuildClaimEntity(ClaimStatus.Submitted) };
        var responseDTOs = new List<ClaimResponseDTO> { new ClaimResponseDTO() };

        _claimRepositoryMock
            .Setup(r => r.GetPendingClaimsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(claims);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(claims))
            .Returns(responseDTOs);

        // Act
        var result = await _sut.GetPendingClaimsAsync(CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Pending claims retrieved successfully.");
        result.Data.Should().BeSameAs(responseDTOs);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetPendingClaimsAsync"/> returns an empty
    /// mapped list when no pending claims exist.
    /// </summary>
    [Fact]
    public async Task GetPendingClaimsAsync_NoPendingClaims_ReturnsEmptyMappedList()
    {
        // Arrange
        var emptyList = new List<ClaimEntity>();
        var emptyDTOs = new List<ClaimResponseDTO>();

        _claimRepositoryMock
            .Setup(r => r.GetPendingClaimsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(emptyList))
            .Returns(emptyDTOs);

        // Act
        var result = await _sut.GetPendingClaimsAsync(CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeSameAs(emptyDTOs);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GetClaimsByCreatorAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimsByCreatorAsync"/> returns a mapped
    /// list of claims for the specified creator.
    /// </summary>
    [Fact]
    public async Task GetClaimsByCreatorAsync_ValidCreator_ReturnsMappedList()
    {
        // Arrange
        const string createdBy = "user@example.com";
        var claims = new List<ClaimEntity> { BuildClaimEntity(ClaimStatus.Draft) };
        var responseDTOs = new List<ClaimResponseDTO> { new ClaimResponseDTO() };

        _claimRepositoryMock
            .Setup(r => r.GetClaimsByCreatorAsync(createdBy, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claims);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(claims))
            .Returns(responseDTOs);

        // Act
        var result = await _sut.GetClaimsByCreatorAsync(createdBy, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Creator claims retrieved successfully.");
        result.Data.Should().BeSameAs(responseDTOs);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetClaimsByCreatorAsync"/> returns an empty
    /// mapped list when the creator has no claims.
    /// </summary>
    [Fact]
    public async Task GetClaimsByCreatorAsync_NoClaimsForCreator_ReturnsEmptyMappedList()
    {
        // Arrange
        const string createdBy = "nobody@example.com";
        var emptyList = new List<ClaimEntity>();
        var emptyDTOs = new List<ClaimResponseDTO>();

        _claimRepositoryMock
            .Setup(r => r.GetClaimsByCreatorAsync(createdBy, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(emptyList))
            .Returns(emptyDTOs);

        // Act
        var result = await _sut.GetClaimsByCreatorAsync(createdBy, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeSameAs(emptyDTOs);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GetApprovedClaimsAsync
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetApprovedClaimsAsync"/> returns a mapped
    /// list of approved claims.
    /// </summary>
    [Fact]
    public async Task GetApprovedClaimsAsync_HasApprovedClaims_ReturnsMappedList()
    {
        // Arrange
        var claims = new List<ClaimEntity> { BuildClaimEntity(ClaimStatus.Approved) };
        var responseDTOs = new List<ClaimResponseDTO> { new ClaimResponseDTO() };

        _claimRepositoryMock
            .Setup(r => r.GetApprovedClaimsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(claims);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(claims))
            .Returns(responseDTOs);

        // Act
        var result = await _sut.GetApprovedClaimsAsync(CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Approved claims retrieved successfully.");
        result.Data.Should().BeSameAs(responseDTOs);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimService.GetApprovedClaimsAsync"/> returns an empty
    /// mapped list when no approved claims exist.
    /// </summary>
    [Fact]
    public async Task GetApprovedClaimsAsync_NoApprovedClaims_ReturnsEmptyMappedList()
    {
        // Arrange
        var emptyList = new List<ClaimEntity>();
        var emptyDTOs = new List<ClaimResponseDTO>();

        _claimRepositoryMock
            .Setup(r => r.GetApprovedClaimsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);
        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ClaimResponseDTO>>(emptyList))
            .Returns(emptyDTOs);

        // Act
        var result = await _sut.GetApprovedClaimsAsync(CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeSameAs(emptyDTOs);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Builds a minimal <see cref="CreateClaimDTO"/> suitable for use in happy-path tests.
    /// </summary>
    private static CreateClaimDTO BuildCreateClaimDTO() =>
        new CreateClaimDTO
        {
            PolicyNumber = "POL-001",
            InsureeNumber = "INS-001",
            HospitalName = "City Hospital",
            Diagnosis = "Fever",
            ClaimAmount = 10000m
        };

    /// <summary>
    /// Builds a <see cref="ClaimEntity"/> pre-populated with test-friendly defaults.
    /// </summary>
    /// <param name="status">The claim status to assign.</param>
    /// <param name="hospitalName">Hospital name; defaults to "City Hospital".</param>
    /// <param name="diagnosis">Diagnosis text; defaults to "Fever".</param>
    /// <param name="claimAmount">Claim amount; defaults to 5000.</param>
    private static ClaimEntity BuildClaimEntity(
        ClaimStatus status,
        string hospitalName = "City Hospital",
        string diagnosis = "Fever",
        decimal claimAmount = 5000m) =>
        new ClaimEntity
        {
            ClaimNumber = "CLM-001",
            PolicyNumber = "POL-001",
            InsureeNumber = "INS-001",
            ClaimStatus = status,
            HospitalName = hospitalName,
            Diagnosis = diagnosis,
            ClaimAmount = claimAmount
        };

    /// <summary>
    /// Configures all mocks required for the <c>CreateClaimAsync</c> happy path.
    /// </summary>
    private void SetupHappyPathMocks(
        CreateClaimDTO request,
        ClaimEntity claimEntity,
        ClaimResponseDTO responseDTO,
        string claimNumber = "CLM-001")
    {
        _claimValidationServiceMock
            .Setup(v => v.ValidateClaimCreationAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _claimNumberGeneratorMock
            .Setup(g => g.GenerateAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(claimNumber);

        _mapperMock.Setup(m => m.Map<ClaimEntity>(request)).Returns(claimEntity);

        _policyRepositoryMock
            .Setup(p => p.GetByPolicyNumberAsync(request.PolicyNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerPolicyEntity?)null);

        _mapperMock.Setup(m => m.Map<ClaimResponseDTO>(claimEntity)).Returns(responseDTO);
    }
}