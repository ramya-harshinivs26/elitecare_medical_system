using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace MedicalInsurance.Application.Services;

/// <summary>
/// Handles document verification operations.
/// </summary>
public class DocumentVerificationService
    : IDocumentVerificationService
{
    private readonly IDocumentVerificationRepository
        _documentVerificationRepository;

    private readonly IClaimDocumentRepository
        _claimDocumentRepository;

    private readonly IMapper _mapper;

    private readonly ILogger<DocumentVerificationService>
        _logger;

    public DocumentVerificationService(
        IDocumentVerificationRepository documentVerificationRepository,
        IClaimDocumentRepository claimDocumentRepository,
        IMapper mapper,
        ILogger<DocumentVerificationService> logger)
    {
        _documentVerificationRepository =
            documentVerificationRepository;

        _claimDocumentRepository =
            claimDocumentRepository;

        _mapper = mapper;

        _logger = logger;
    }

    /// <summary>
    /// Creates or updates document verification.
    /// </summary>
    public async Task VerifyDocumentAsync(
        DocumentVerificationDTO dto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Document verification started. DocumentId: {DocumentId}",
            dto.ClaimDocumentId);

        var document =
            await _claimDocumentRepository
                .GetByIdAsync(
                    dto.ClaimDocumentId,
                    cancellationToken);

        if (document is null)
        {
            throw new NotFoundException(
                $"Claim document '{dto.ClaimDocumentId}' not found.");
        }

        var existingVerification =
            await _documentVerificationRepository
                .GetByClaimDocumentIdAsync(
                    dto.ClaimDocumentId);

        if (existingVerification is null)
        {
            var verification =
                new DocumentVerificationEntity
                {
                    ClaimDocumentId =
                        dto.ClaimDocumentId,

                    VerificationStatus =
                        dto.VerificationStatus,

                    VerifiedByUserId =
                        dto.VerifiedByUserId,

                    VerifiedDate =
                        DateTime.UtcNow,

                    Remarks =
                        dto.Remarks,

                    CreatedDate =
                        DateTime.UtcNow
                };

            await _documentVerificationRepository
                .AddAsync(verification);

            await _documentVerificationRepository
                .SaveChangesAsync();

            _logger.LogInformation(
                "Document verification created successfully. DocumentId: {DocumentId}",
                dto.ClaimDocumentId);

            return;
        }

        existingVerification.VerificationStatus =
            dto.VerificationStatus;

        existingVerification.VerifiedByUserId =
            dto.VerifiedByUserId;

        existingVerification.VerifiedDate =
            DateTime.UtcNow;

        existingVerification.Remarks =
            dto.Remarks;

        existingVerification.UpdatedDate =
            DateTime.UtcNow;

        await _documentVerificationRepository
            .UpdateAsync(existingVerification);

        await _documentVerificationRepository
            .SaveChangesAsync();

        _logger.LogInformation(
            "Document verification updated successfully. DocumentId: {DocumentId}",
            dto.ClaimDocumentId);
    }

    /// <summary>
    /// Gets verification details for a document.
    /// </summary>
    public async Task<DocumentVerificationDTO?>
        GetByClaimDocumentIdAsync(
            int claimDocumentId)
    {
        var verification =
            await _documentVerificationRepository
                .GetByClaimDocumentIdAsync(
                    claimDocumentId);

        if (verification is null)
        {
            return null;
        }

        return _mapper.Map<DocumentVerificationDTO>(
            verification);
    }

    /// <summary>
    /// Gets all verification records for a claim.
    /// </summary>
    public async Task<IEnumerable<DocumentVerificationDTO>>
        GetByClaimNumberAsync(
            string claimNumber)
    {
        var verifications =
            await _documentVerificationRepository
                .GetByClaimNumberAsync(
                    claimNumber);

        return _mapper.Map<
            IEnumerable<DocumentVerificationDTO>>(
                verifications);
    }
}