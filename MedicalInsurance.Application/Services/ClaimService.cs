using AutoMapper;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Exceptions;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsuranceClaim.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace MedicalInsurance.Application.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _claimRepository;
    private readonly IClaimDocumentRepository _claimDocumentRepository;
    private readonly IClaimValidationService _claimValidationService;
    private readonly IClaimNumberGenerator _claimNumberGenerator;
    private readonly IPolicyRepository _policyRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ClaimService> _logger;

    public ClaimService(
        IClaimRepository claimRepository,
        IClaimDocumentRepository claimDocumentRepository,
        IClaimValidationService claimValidationService,
        IClaimNumberGenerator claimNumberGenerator,
        IPolicyRepository policyRepository,
        IMapper mapper,
        ILogger<ClaimService> logger)
    {
        _claimRepository = claimRepository;
        _claimDocumentRepository = claimDocumentRepository;
        _claimValidationService = claimValidationService;
        _claimNumberGenerator = claimNumberGenerator;
        _policyRepository = policyRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<ClaimResponseDTO>>
        CreateClaimAsync(
            CreateClaimDTO request,
            CancellationToken cancellationToken)
    {
        await _claimValidationService
            .ValidateClaimCreationAsync(
                request,
                cancellationToken);

        string claimNumber =
            await _claimNumberGenerator
                .GenerateAsync(cancellationToken);

        var claim = _mapper.Map<ClaimEntity>(request);

        claim.ClaimNumber = claimNumber;
        claim.ClaimStatus = ClaimStatus.Draft;
        claim.SubmissionDate = null;
        claim.CreatedDate = DateTime.UtcNow;
        claim.ModifiedDate = DateTime.UtcNow;
        claim.IsActive = true;

        var policy = await _policyRepository.GetByPolicyNumberAsync(request.PolicyNumber, cancellationToken);
        if (policy != null)
        {
            claim.CoverageAvailableAtClaimTime = policy.RemainingCoverageAmount;
        }

        await _claimRepository.AddAsync(
            claim,
            cancellationToken);

        _logger.LogInformation(
            "Claim Created. ClaimNumber:{ClaimNumber}, PolicyNumber:{PolicyNumber}, InsureeNumber:{InsureeNumber}",
            claim.ClaimNumber,
            claim.PolicyNumber,
            claim.InsureeNumber);

        var response =
            _mapper.Map<ClaimResponseDTO>(claim);

        return ApiResponse<ClaimResponseDTO>.SuccessResponse(
            response,
            "Claim created successfully.");
    }

    public async Task<ApiResponse<ClaimResponseDTO>>
        SubmitClaimAsync(
            string claimNumber,
            CancellationToken cancellationToken)
    {
        var claim =
            await _claimRepository
                .GetByClaimNumberAsync(
                    claimNumber,
                    cancellationToken);

        if (claim is null)
        {
            throw new BusinessException(
                "Claim not found.");
        }

        if (claim.ClaimStatus != ClaimStatus.Draft)
        {
            throw new BusinessException(
                "Only draft claims can be submitted.");
        }

        if (string.IsNullOrWhiteSpace(claim.HospitalName))
        {
            throw new BusinessException(
                "Hospital name is required.");
        }

        if (string.IsNullOrWhiteSpace(claim.Diagnosis))
        {
            throw new BusinessException(
                "Diagnosis is required.");
        }

        if (claim.ClaimAmount <= 0)
        {
            throw new BusinessException(
                "Claim amount must be greater than zero.");
        }

        var documents =
            await _claimDocumentRepository
                .GetByClaimNumberAsync(
                    claimNumber,
                    cancellationToken);

        if (!documents.Any())
        {
            throw new BusinessException(
                "At least one document must be uploaded before submission.");
        }

        claim.ClaimStatus = ClaimStatus.Submitted;
        claim.SubmissionDate = DateTime.UtcNow;
        claim.ModifiedDate = DateTime.UtcNow;

        await _claimRepository.UpdateAsync(
            claim,
            cancellationToken);

        _logger.LogInformation(
            "Claim Submitted. ClaimNumber:{ClaimNumber}, PolicyNumber:{PolicyNumber}, InsureeNumber:{InsureeNumber}",
            claim.ClaimNumber,
            claim.PolicyNumber,
            claim.InsureeNumber);

        var response =
            _mapper.Map<ClaimResponseDTO>(claim);

        return ApiResponse<ClaimResponseDTO>.SuccessResponse(
            response,
            "Claim submitted successfully.");
    }

    public async Task<ApiResponse<ClaimResponseDTO>>
        GetClaimByNumberAsync(
            string claimNumber,
            CancellationToken cancellationToken)
    {
        var claim =
            await _claimRepository
                .GetByClaimNumberAsync(
                    claimNumber,
                    cancellationToken);

        if (claim is null)
        {
            throw new BusinessException(
                "Claim not found.");
        }

        var response =
            _mapper.Map<ClaimResponseDTO>(claim);

        return ApiResponse<ClaimResponseDTO>.SuccessResponse(
            response,
            "Claim retrieved successfully.");
    }

    public async Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
        GetClaimsByPolicyAsync(
            string policyNumber,
            CancellationToken cancellationToken)
    {
        var claims =
            await _claimRepository
                .GetByPolicyNumberAsync(
                    policyNumber,
                    cancellationToken);

        var response =
            _mapper.Map<IReadOnlyList<ClaimResponseDTO>>(
                claims);

        return ApiResponse<IReadOnlyList<ClaimResponseDTO>>
            .SuccessResponse(
                response,
                "Claims retrieved successfully.");
    }

    public async Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
        GetClaimsByInsureeAsync(
            string insureeNumber,
            CancellationToken cancellationToken)
    {
        var claims =
            await _claimRepository
                .GetByInsureeNumberAsync(
                    insureeNumber,
                    cancellationToken);

        var response =
            _mapper.Map<IReadOnlyList<ClaimResponseDTO>>(
                claims);

        return ApiResponse<IReadOnlyList<ClaimResponseDTO>>
            .SuccessResponse(
                response,
                "Claims retrieved successfully.");
    }

    public async Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
        GetPendingClaimsAsync(
            CancellationToken cancellationToken)
    {
        var claims =
            await _claimRepository
                .GetPendingClaimsAsync(
                    cancellationToken);

        var response =
            _mapper.Map<IReadOnlyList<ClaimResponseDTO>>(
                claims);

        return ApiResponse<IReadOnlyList<ClaimResponseDTO>>
            .SuccessResponse(
                response,
                "Pending claims retrieved successfully.");
    }

    public async Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
        GetClaimsByCreatorAsync(
            string createdBy,
            CancellationToken cancellationToken)
    {
        var claims =
            await _claimRepository
                .GetClaimsByCreatorAsync(
                    createdBy,
                    cancellationToken);

        var response =
            _mapper.Map<IReadOnlyList<ClaimResponseDTO>>(
                claims);

        return ApiResponse<IReadOnlyList<ClaimResponseDTO>>
            .SuccessResponse(
                response,
                "Creator claims retrieved successfully.");
    }

    public async Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
        GetClaimsByHospitalAsync(
            string hospitalCode,
            CancellationToken cancellationToken)
    {
        var claims =
            await _claimRepository
                .GetClaimsByHospitalAsync(
                    hospitalCode,
                    cancellationToken);

        var response =
            _mapper.Map<IReadOnlyList<ClaimResponseDTO>>(
                claims);

        return ApiResponse<IReadOnlyList<ClaimResponseDTO>>
            .SuccessResponse(
                response,
                "Hospital claims retrieved successfully.");
    }

    public async Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
        GetApprovedClaimsAsync(
            CancellationToken cancellationToken)
    {
        var claims =
            await _claimRepository
                .GetApprovedClaimsAsync(
                    cancellationToken);

        var response =
            _mapper.Map<IReadOnlyList<ClaimResponseDTO>>(
                claims);

        return ApiResponse<IReadOnlyList<ClaimResponseDTO>>
            .SuccessResponse(
                response,
                "Approved claims retrieved successfully.");
    }
}