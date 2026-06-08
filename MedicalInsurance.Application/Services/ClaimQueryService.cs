using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace MedicalInsurance.Application.Services;

/// <summary>
/// Handles claim query operations.
/// </summary>
public class ClaimQueryService : IClaimQueryService
{
    private readonly IClaimQueryRepository _claimQueryRepository;
    private readonly IClaimReviewRepository _claimReviewRepository;
    private readonly IClaimStatusHistoryService _historyService;
    private readonly IMapper _mapper;
    private readonly ILogger<ClaimQueryService> _logger;

    public ClaimQueryService(
        IClaimQueryRepository claimQueryRepository,
        IClaimReviewRepository claimReviewRepository,
        IClaimStatusHistoryService historyService,
        IMapper mapper,
        ILogger<ClaimQueryService> logger)
    {
        _claimQueryRepository = claimQueryRepository;
        _claimReviewRepository = claimReviewRepository;
        _historyService = historyService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Raises a query against a claim.
    /// </summary>
    public async Task RaiseQueryAsync(
        RaiseClaimQueryDTO dto)
    {
        _logger.LogInformation(
            "Raising query for claim {ClaimNumber}",
            dto.ClaimNumber);

        var review =
            await _claimReviewRepository
                .GetByClaimNumberAsync(dto.ClaimNumber);

        if (review == null)
        {
            throw new NotFoundException(
                $"Claim review not found for claim number {dto.ClaimNumber}");
        }

        var query = new ClaimQueryEntity
        {
            ClaimNumber = dto.ClaimNumber,
            QueryText = dto.QueryText,
            QueryRaisedDate = DateTime.UtcNow,
            Status = "Raised",
            CreatedDate = DateTime.UtcNow
        };

        await _claimQueryRepository.AddAsync(query);

        review.ReviewStatus =
            ClaimReviewStatus.QueryRaised;

        review.UpdatedDate =
            DateTime.UtcNow;

        await _claimReviewRepository.UpdateAsync(review);

        await _claimQueryRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            dto.ClaimNumber,
            ClaimReviewStatus.UnderReview.ToString(),
            ClaimReviewStatus.QueryRaised.ToString(),
            dto.RaisedByUserId,
            "Additional information requested.");

        _logger.LogInformation(
            "Query raised successfully for claim {ClaimNumber}",
            dto.ClaimNumber);
    }

    /// <summary>
    /// Responds to an existing query.
    /// </summary>
    public async Task RespondQueryAsync(
        RespondClaimQueryDTO dto)
    {
        _logger.LogInformation(
            "Responding to query {ClaimQueryId}",
            dto.ClaimQueryId);

        var query =
            await _claimQueryRepository
                .GetByIdAsync(dto.ClaimQueryId);

        if (query == null)
        {
            throw new NotFoundException(
                $"Claim query {dto.ClaimQueryId} not found.");
        }

        query.ResponseText =
            dto.ResponseText;

        query.ResponseDate =
            DateTime.UtcNow;

        query.Status =
            "Responded";

        query.UpdatedDate =
            DateTime.UtcNow;

        await _claimQueryRepository.UpdateAsync(query);

        var review =
            await _claimReviewRepository
                .GetByClaimNumberAsync(query.ClaimNumber);

        if (review != null)
        {
            review.ReviewStatus =
                ClaimReviewStatus.QueryResponded;

            review.UpdatedDate =
                DateTime.UtcNow;

            await _claimReviewRepository
                .UpdateAsync(review);
        }

        await _claimQueryRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            query.ClaimNumber,
            ClaimReviewStatus.QueryRaised.ToString(),
            ClaimReviewStatus.QueryResponded.ToString(),
            dto.RespondedByUserId,
            "Query response received.");

        _logger.LogInformation(
            "Query responded successfully for claim {ClaimNumber}",
            query.ClaimNumber);
    }

    /// <summary>
    /// Gets all queries for a claim.
    /// </summary>
    public async Task<IEnumerable<ClaimQueryDTO>>
        GetByClaimNumberAsync(
            string claimNumber)
    {
        var queries =
            await _claimQueryRepository
                .GetByClaimNumberAsync(claimNumber);

        return _mapper.Map<
            IEnumerable<ClaimQueryDTO>>
            (queries);
    }

    /// <summary>
    /// Gets all pending queries for a hospital user.
    /// </summary>
    public async Task<IEnumerable<PendingClaimQueryDTO>>
        GetPendingQueriesForUserAsync(string userId)
    {
        var queries =
            await _claimQueryRepository
                .GetPendingQueriesByCreatorAsync(userId);

        var dtos = queries.Select(q => new PendingClaimQueryDTO
        {
            ClaimQueryId = q.ClaimQueryId,
            ClaimNumber = q.ClaimNumber,
            ClaimAmount = q.Claim?.ClaimAmount ?? 0,
            QueryText = q.QueryText,
            QueryRaisedDate = q.QueryRaisedDate,
            Status = q.Status
        });

        return dtos;
    }
}