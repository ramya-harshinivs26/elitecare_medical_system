using AutoMapper;
using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace MedicalInsurance.Tests.Services;

public class ClaimDocumentServiceTests
{
    private readonly Mock<IClaimDocumentRepository> _repoMock;
    private readonly Mock<IWebHostEnvironment> _envMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ClaimDocumentService>> _loggerMock;
    private readonly ClaimDocumentService _service;

    public ClaimDocumentServiceTests()
    {
        _repoMock = new Mock<IClaimDocumentRepository>();
        _envMock = new Mock<IWebHostEnvironment>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ClaimDocumentService>>();

        _envMock.Setup(e => e.ContentRootPath).Returns(Directory.GetCurrentDirectory());

        _service = new ClaimDocumentService(
            _repoMock.Object,
            _envMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task UploadDocumentAsync_ThrowsBusinessException_WhenFileMissing()
    {
        var dto = new UploadClaimDocumentDTO { ClaimNumber = "CLM-1", File = null! };

        var action = async () => await _service.UploadDocumentAsync(dto, CancellationToken.None);

        await action.Should().ThrowAsync<BusinessException>().WithMessage("File is required.");
    }

    [Fact]
    public async Task UploadDocumentAsync_ThrowsBusinessException_WhenFileTooLarge()
    {
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.pdf");
        fileMock.Setup(f => f.ContentType).Returns("application/pdf");
        fileMock.Setup(f => f.Length).Returns(11 * 1024 * 1024); // 11MB
        var dto = new UploadClaimDocumentDTO { ClaimNumber = "CLM-1", File = fileMock.Object };

        var action = async () => await _service.UploadDocumentAsync(dto, CancellationToken.None);

        await action.Should().ThrowAsync<BusinessException>().WithMessage("Maximum file size is 10 MB.");
    }

    [Fact]
    public async Task GetDocumentsAsync_ReturnsDocuments()
    {
        var docs = new List<ClaimDocument> { new ClaimDocument { ClaimNumber = "CLM-1" } };
        var dtos = new List<ClaimDocumentResponseDTO> { new ClaimDocumentResponseDTO { ClaimNumber = "CLM-1" } };
        _repoMock.Setup(r => r.GetByClaimNumberAsync("CLM-1", It.IsAny<CancellationToken>())).ReturnsAsync(docs);
        _mapperMock.Setup(m => m.Map<IReadOnlyList<ClaimDocumentResponseDTO>>(docs)).Returns(dtos);

        var result = await _service.GetDocumentsAsync("CLM-1", CancellationToken.None);

        result.Should().BeEquivalentTo(dtos);
    }

    [Fact]
    public async Task DownloadAsync_ThrowsBusinessException_WhenDocumentNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((ClaimDocument?)null);

        var action = async () => await _service.DownloadAsync(1, CancellationToken.None);

        await action.Should().ThrowAsync<BusinessException>().WithMessage("Document not found.");
    }

    [Fact]
    public async Task DeleteAsync_ThrowsException_WhenDocumentNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((ClaimDocument?)null);

        var action = async () => await _service.DeleteAsync(1, CancellationToken.None);

        await action.Should().ThrowAsync<Exception>().WithMessage("Document not found.");
    }

    [Fact]
    public async Task DeleteAsync_DeletesDocument_WhenFound()
    {
        var doc = new ClaimDocument { ClaimDocumentId = 1, FilePath = "fake/path.pdf" };
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(doc);

        var result = await _service.DeleteAsync(1, CancellationToken.None);

        _repoMock.Verify(r => r.DeleteAsync(doc, It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        result.Success.Should().BeTrue();
    }
}
