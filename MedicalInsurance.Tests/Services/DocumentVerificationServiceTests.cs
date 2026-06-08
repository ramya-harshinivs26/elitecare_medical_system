using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class DocumentVerificationServiceTests
{
    private readonly Mock<IDocumentVerificationRepository> _repoMock;
    private readonly Mock<IClaimDocumentRepository> _docRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<DocumentVerificationService>> _loggerMock;
    private readonly DocumentVerificationService _service;

    public DocumentVerificationServiceTests()
    {
        _repoMock = new Mock<IDocumentVerificationRepository>();
        _docRepoMock = new Mock<IClaimDocumentRepository>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<DocumentVerificationService>>();

        _service = new DocumentVerificationService(
            _repoMock.Object,
            _docRepoMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task VerifyDocumentAsync_ThrowsNotFound_WhenDocumentDoesNotExist()
    {
        var dto = new DocumentVerificationDTO { ClaimDocumentId = 1 };
        _docRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((ClaimDocument?)null);

        var action = async () => await _service.VerifyDocumentAsync(dto, CancellationToken.None);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task VerifyDocumentAsync_AddsVerification_WhenNew()
    {
        var dto = new DocumentVerificationDTO { ClaimDocumentId = 1, VerificationStatus = DocumentVerificationStatus.Verified };
        var doc = new ClaimDocument { ClaimDocumentId = 1 };
        _docRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(doc);
        _repoMock.Setup(r => r.GetByClaimDocumentIdAsync(1)).ReturnsAsync((DocumentVerificationEntity?)null);

        await _service.VerifyDocumentAsync(dto, CancellationToken.None);

        _repoMock.Verify(r => r.AddAsync(It.IsAny<DocumentVerificationEntity>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task VerifyDocumentAsync_UpdatesVerification_WhenExists()
    {
        var dto = new DocumentVerificationDTO { ClaimDocumentId = 1, VerificationStatus = DocumentVerificationStatus.Rejected };
        var doc = new ClaimDocument { ClaimDocumentId = 1 };
        var existing = new DocumentVerificationEntity { ClaimDocumentId = 1, VerificationStatus = DocumentVerificationStatus.Pending };
        _docRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(doc);
        _repoMock.Setup(r => r.GetByClaimDocumentIdAsync(1)).ReturnsAsync(existing);

        await _service.VerifyDocumentAsync(dto, CancellationToken.None);

        _repoMock.Verify(r => r.UpdateAsync(existing), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        existing.VerificationStatus.Should().Be(DocumentVerificationStatus.Rejected);
    }

    [Fact]
    public async Task GetByClaimDocumentIdAsync_ReturnsVerification()
    {
        var verification = new DocumentVerificationEntity { ClaimDocumentId = 1 };
        var dto = new DocumentVerificationDTO { ClaimDocumentId = 1 };
        _repoMock.Setup(r => r.GetByClaimDocumentIdAsync(1)).ReturnsAsync(verification);
        _mapperMock.Setup(m => m.Map<DocumentVerificationDTO>(verification)).Returns(dto);

        var result = await _service.GetByClaimDocumentIdAsync(1);

        result.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetByClaimDocumentIdAsync_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByClaimDocumentIdAsync(1)).ReturnsAsync((DocumentVerificationEntity?)null);

        var result = await _service.GetByClaimDocumentIdAsync(1);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByClaimNumberAsync_ReturnsVerifications()
    {
        var verifications = new List<DocumentVerificationEntity> { new DocumentVerificationEntity() };
        var dtos = new List<DocumentVerificationDTO> { new DocumentVerificationDTO() };
        _repoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1")).ReturnsAsync(verifications);
        _mapperMock.Setup(m => m.Map<IEnumerable<DocumentVerificationDTO>>(verifications)).Returns(dtos);

        var result = await _service.GetByClaimNumberAsync("CLM-1");

        result.Should().BeEquivalentTo(dtos);
    }
}
