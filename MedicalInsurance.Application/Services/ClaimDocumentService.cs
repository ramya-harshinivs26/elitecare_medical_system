using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Exceptions;

namespace MedicalInsurance.Application.Services;

public class ClaimDocumentService : IClaimDocumentService
{
    private readonly IClaimDocumentRepository _documentRepository;
    private readonly IWebHostEnvironment _environment;
    private readonly IMapper _mapper;
    private readonly ILogger<ClaimDocumentService> _logger;

    private static readonly string[] AllowedExtensions =
    {
        ".pdf",
        ".jpg",
        ".jpeg",
        ".png"
    };

    private static readonly string[] AllowedContentTypes =
    {
        "application/pdf",
        "image/jpeg",
        "image/jpg",
        "image/png"
    };

    private const long MaxFileSize =
        10 * 1024 * 1024; // 10 MB

    public ClaimDocumentService(
        IClaimDocumentRepository documentRepository,
        IWebHostEnvironment environment,
        IMapper mapper,
        ILogger<ClaimDocumentService> logger)
    {
        _documentRepository = documentRepository;
        _environment = environment;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<ClaimDocumentResponseDTO>>
        UploadDocumentAsync(
            UploadClaimDocumentDTO request,
            CancellationToken cancellationToken)
    {
        if (request.File == null)
        {
            throw new BusinessException(
                "File is required.");
        }

        string extension =
            Path.GetExtension(
                request.File.FileName)
            .ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            _logger.LogWarning(
                "Invalid file extension. ClaimNumber:{ClaimNumber}",
                request.ClaimNumber);

            throw new BusinessException(
                "Only PDF, JPG, JPEG and PNG files are allowed.");
        }

        if (!AllowedContentTypes.Contains(
            request.File.ContentType))
        {
            _logger.LogWarning(
                "Invalid content type. ClaimNumber:{ClaimNumber}",
                request.ClaimNumber);

            throw new BusinessException(
                "Invalid file type.");
        }

        if (request.File.Length > MaxFileSize)
        {
            _logger.LogWarning(
                "File size exceeded. ClaimNumber:{ClaimNumber}",
                request.ClaimNumber);

            throw new BusinessException(
                "Maximum file size is 10 MB.");
        }

        string uploadsFolder =
            Path.Combine(
                _environment.ContentRootPath,
                "uploads",
                "claims",
                request.ClaimNumber);

        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(
                uploadsFolder);
        }

        string generatedFileName =
            $"{Guid.NewGuid()}{extension}";

        string physicalPath =
            Path.Combine(
                uploadsFolder,
                generatedFileName);

        await using (var stream =
                     new FileStream(
                         physicalPath,
                         FileMode.Create))
        {
            await request.File.CopyToAsync(
                stream,
                cancellationToken);
        }

        string relativePath =
            Path.Combine(
                "uploads",
                "claims",
                request.ClaimNumber,
                generatedFileName)
            .Replace("\\", "/");

        var document = new ClaimDocument
        {
            ClaimNumber = request.ClaimNumber,
            DocumentType = request.DocumentType,

            FileName = generatedFileName,

            OriginalFileName =
                request.File.FileName,

            FilePath = relativePath,

            ContentType =
                request.File.ContentType,

            FileSize =
                request.File.Length,

            UploadedDate =
                DateTime.UtcNow,

            IsVerified = false,

            CreatedDate =
                DateTime.UtcNow,

            ModifiedDate =
                DateTime.UtcNow,

            IsActive = true
        };

        await _documentRepository.AddAsync(
            document,
            cancellationToken);

        await _documentRepository.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Document Uploaded. ClaimNumber:{ClaimNumber}, FileName:{FileName}",
            document.ClaimNumber,
            document.FileName);

        var response =
            _mapper.Map<ClaimDocumentResponseDTO>(
                document);

        return ApiResponse<ClaimDocumentResponseDTO>
            .SuccessResponse(
                response,
                "Document uploaded successfully.");
    }

    public async Task<IReadOnlyList<ClaimDocumentResponseDTO>>
        GetDocumentsAsync(
            string claimNumber,
            CancellationToken cancellationToken)
    {
        var documents =
            await _documentRepository
                .GetByClaimNumberAsync(
                    claimNumber,
                    cancellationToken);

        return _mapper.Map<
            IReadOnlyList<ClaimDocumentResponseDTO>>(
            documents);
    }

    public async Task<ClaimDocumentDownloadDTO>
        DownloadAsync(
            int claimDocumentId,
            CancellationToken cancellationToken)
    {
        var document =
            await _documentRepository
                .GetByIdAsync(
                    claimDocumentId,
                    cancellationToken);

        if (document == null)
        {
            throw new BusinessException(
                "Document not found.");
        }

        string physicalPath =
            Path.Combine(
                _environment.ContentRootPath,
                document.FilePath);

        if (!File.Exists(physicalPath))
        {
            throw new BusinessException(
                "Physical file not found.");
        }

        byte[] fileBytes =
            await File.ReadAllBytesAsync(
                physicalPath,
                cancellationToken);

        _logger.LogInformation(
            "Document Downloaded. ClaimDocumentId:{ClaimDocumentId}",
            claimDocumentId);

        return new ClaimDocumentDownloadDTO
        {
            FileContent = fileBytes,
            FileName = document.OriginalFileName,
            ContentType = document.ContentType
        };
    }

    public async Task<ApiResponse<string>> DeleteAsync(
    int claimDocumentId,
    CancellationToken cancellationToken)
    {
        var document =
            await _documentRepository
                .GetByIdAsync(
                    claimDocumentId,
                    cancellationToken);

        if (document == null)
        {
            throw new Exception(
                "Document not found.");
        }

        string physicalPath =
            Path.Combine(
                _environment.ContentRootPath,
                document.FilePath);

        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }

        await _documentRepository.DeleteAsync(
            document,
            cancellationToken);

        await _documentRepository.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Document Deleted. ClaimDocumentId:{ClaimDocumentId}",
            claimDocumentId);

        return ApiResponse<string>.SuccessResponse(
            "Deleted",
            "Document deleted successfully.");
    }
}