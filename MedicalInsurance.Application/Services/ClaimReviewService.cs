using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsurance.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using MedicalInsurance.Application.DTO;
using MedicalInsuranceClaim.Domain.Enums;

namespace MedicalInsurance.Application.Services;

/// <summary>
/// Handles claim review workflow operations.
/// </summary>
public class ClaimReviewService : IClaimReviewService
{
    private readonly IClaimRepository _claimRepository;
    private readonly IPolicyRepository _policyRepository;
    private readonly IClaimReviewRepository _reviewRepository;
    private readonly IClaimStatusHistoryService _historyService;
   // private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ClaimReviewService> _logger;

    public ClaimReviewService(
        IClaimRepository claimRepository,
        IPolicyRepository policyRepository,
        IClaimReviewRepository reviewRepository,
        IClaimStatusHistoryService historyService,
        //IUnitOfWork unitOfWork,
        ILogger<ClaimReviewService> logger)
    {
        _claimRepository = claimRepository;
        _policyRepository = policyRepository;
        _reviewRepository = reviewRepository;
        _historyService = historyService;
       // _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Assigns a claim to a reviewer.
    /// Creates a review record and moves to the under review status.
    /// </summary>
    /// <param name ="dto">Contains the Claim number, reviewer id and assignment details.
    /// </param>
    /// <returns>Tasks representing asynchronous operations</returns>
    /// <exception cref="NotFoundException">Thrown when claim does not exist</exception>
    /// <exception cref="BusinessException".Thrown when claim is already assigned for review.</exception>
    
    public async Task AssignClaimAsync(
     AssignClaimReviewDTO dto)
    {
        _logger.LogInformation(
            "Claim assignment started. ClaimNumber: {ClaimNumber}, Reviewer: {ReviewerUserId}",
            dto.ClaimNumber,
            dto.ReviewerUserId);

        var claim = await _claimRepository
            .GetByClaimNumberAsync(
                dto.ClaimNumber,
                CancellationToken.None);

        if (claim is null)
        {
            throw new NotFoundException(
                $"Claim '{dto.ClaimNumber}' not found.");
        }

        var existingReview =
            await _reviewRepository
                .GetByClaimNumberAsync(dto.ClaimNumber);

        if (existingReview is not null)
        {
            throw new BusinessException(
                "Claim is already assigned for review.");
        }

        var review = new ClaimReviewEntity
        {
            ClaimNumber = dto.ClaimNumber,
            ReviewerUserId = dto.ReviewerUserId,
            ReviewStatus = ClaimReviewStatus.Assigned,
            ReviewDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        claim.ClaimStatus = ClaimStatus.UnderReview;
        claim.ModifiedDate = DateTime.UtcNow;

        await _reviewRepository.AddAsync(review);
        await _claimRepository.UpdateAsync(claim, CancellationToken.None);
        await _reviewRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            claimNumber: dto.ClaimNumber,
            oldStatus: "Submitted",
            newStatus: ClaimReviewStatus.Assigned.ToString(),
            changedBy: dto.AssignedByUserId,
            remarks: "Claim assigned to reviewer.");

        _logger.LogInformation(
            "Claim assigned successfully. ClaimNumber: {ClaimNumber}",
            dto.ClaimNumber);
    }
    /// <summary>
    /// Starts the review process for an assigned claim.
    /// </summary>
    /// <param name="claimNumber">Claim Number to review</param>
    /// <returns>Task representing asynchronous operation.</returns>
    /// <exception cref="NotFoundException">/// Thrown when review record is not found.</exception>
    /// <exception cref="BusinessException">Thrown when the review record is not in Assigned Status</exception>

    public async Task StartReviewAsync(string claimNumber)
    {
        var review = await _reviewRepository.GetByClaimNumberAsync(claimNumber);
        if (review is null)
            throw new NotFoundException($"Review for Claim '{claimNumber}' not found.");

        if (review.ReviewStatus != ClaimReviewStatus.Assigned)
            throw new BusinessException("Claim must be assigned before starting review.");

        var claim = await _claimRepository.GetByClaimNumberAsync(claimNumber, CancellationToken.None);
        if (claim != null)
        {
            claim.ClaimStatus = ClaimStatus.UnderReview;
            claim.ModifiedDate = DateTime.UtcNow;
            await _claimRepository.UpdateAsync(claim, CancellationToken.None);
        }

        review.ReviewStatus = ClaimReviewStatus.UnderReview;
        review.UpdatedDate = DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(review);
        await _reviewRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            claimNumber: claimNumber,
            oldStatus: ClaimReviewStatus.Assigned.ToString(),
            newStatus: ClaimReviewStatus.UnderReview.ToString(),
            changedBy: review.ReviewerUserId,
            remarks: "Review started.");
    }
    /// <summary>
    /// Decides the claim amount for full approval
    /// </summary>
    /// <param name="dto">Approval information including claim number,approved amount</param>
    /// <returns>Task representing asynchronous operation.</returns>
    /// <exception cref="NotFoundException">Thrown when claim or record not found</exception>
    /// <exception cref="BusinessException">Thrown when approved amount exceeded than coverage amount</exception>

    public async Task RecommendApprovalAsync(ApproveClaimDTO dto)
    {
        var review = await _reviewRepository.GetByClaimNumberAsync(dto.ClaimNumber);
        if (review is null)
            throw new NotFoundException($"Review for Claim '{dto.ClaimNumber}' not found.");

        var claim = await _claimRepository.GetByClaimNumberAsync(dto.ClaimNumber, CancellationToken.None);
        if (claim is null)
            throw new NotFoundException($"Claim '{dto.ClaimNumber}' not found.");

        var policy = await _policyRepository.GetByPolicyNumberAsync(claim.PolicyNumber, CancellationToken.None);
        var availableCoverage = policy?.RemainingCoverageAmount ?? claim.CoverageAvailableAtClaimTime;

        if (dto.ApprovedAmount > availableCoverage)
            throw new BusinessException($"Approved amount cannot exceed available coverage.");

        review.Decision = ClaimDecision.Approve;
        review.ReviewStatus = ClaimReviewStatus.RecommendedForApproval;
        review.ApprovedAmount = dto.ApprovedAmount;
        review.ReviewRemarks = dto.Remarks;
        review.UpdatedDate = DateTime.UtcNow;

        claim.ClaimStatus = ClaimStatus.Approved;
        claim.ModifiedDate = DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(review);
        await _claimRepository.UpdateAsync(claim, CancellationToken.None);
        await _reviewRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            claimNumber: dto.ClaimNumber,
            oldStatus: "UnderReview",
            newStatus: "Approved",
            changedBy: dto.ReviewerUserId,
            remarks: dto.Remarks ?? "Claim Approved.");
    }
    /// <summary>
    /// Decides the claim for partial approval
    /// </summary>
    /// <param name="dto">Partial approval information including approved and requested amounts.</param>
    /// <returns>Task representing asynchronous operation</returns>
    /// <exception cref="NotFoundException">Thrown when claim number is not found</exception>
    /// <exception cref="BusinessException">Thrown when approved amount exceeds the available coverage amount.</exception>
    public async Task RecommendPartialApprovalAsync(PartialApproveClaimDTO dto)
    {
        var review = await _reviewRepository.GetByClaimNumberAsync(dto.ClaimNumber);
        if (review is null)
            throw new NotFoundException($"Review for Claim '{dto.ClaimNumber}' not found.");

        var claim = await _claimRepository.GetByClaimNumberAsync(dto.ClaimNumber, CancellationToken.None);
        if (claim is null)
            throw new NotFoundException($"Claim '{dto.ClaimNumber}' not found.");

        var policy = await _policyRepository.GetByPolicyNumberAsync(claim.PolicyNumber, CancellationToken.None);
        var availableCoverage = policy?.RemainingCoverageAmount ?? claim.CoverageAvailableAtClaimTime;

        if (dto.ApprovedAmount > availableCoverage)
            throw new BusinessException($"Approved amount cannot exceed available coverage.");

        if (dto.ApprovedAmount >= dto.RequestedAmount)
            throw new BusinessException("For partial approval, approved amount must be less than requested amount.");

        review.Decision = ClaimDecision.PartialApprove;
        review.ReviewStatus = ClaimReviewStatus.RecommendedForPartialApproval;
        review.ApprovedAmount = dto.ApprovedAmount;
        review.ReviewRemarks = dto.Remarks;
        review.UpdatedDate = DateTime.UtcNow;

        claim.ClaimStatus = ClaimStatus.PartiallyApproved;
        claim.ModifiedDate = DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(review);
        await _claimRepository.UpdateAsync(claim, CancellationToken.None);
        await _reviewRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            claimNumber: dto.ClaimNumber,
            oldStatus: "UnderReview",
            newStatus: "PartiallyApproved",
            changedBy: dto.ReviewerUserId,
            remarks: dto.Remarks);
    }

    /// <summary>
    /// Decides the claim for rejection.
    /// </summary>
    /// <param name="dto">Contains rejection reason and reviewer details.></param>
    /// <returns>Task representing asynchronous operation</returns>
    /// <exception cref="NotFoundException">Thrown when claim or review record is not found</exception>
    public async Task RecommendRejectionAsync(RejectClaimDTO dto)
    {
        var review = await _reviewRepository.GetByClaimNumberAsync(dto.ClaimNumber);
        if (review is null)
            throw new NotFoundException($"Review for Claim '{dto.ClaimNumber}' not found.");
            
        var claim = await _claimRepository.GetByClaimNumberAsync(dto.ClaimNumber, CancellationToken.None);
        if (claim is null)
            throw new NotFoundException($"Claim '{dto.ClaimNumber}' not found.");

        review.Decision = ClaimDecision.Reject;
        review.ReviewStatus = ClaimReviewStatus.RecommendedForRejection;
        review.ApprovedAmount = 0;
        review.ReviewRemarks = dto.RejectionReason;
        review.UpdatedDate = DateTime.UtcNow;

        claim.ClaimStatus = ClaimStatus.Rejected;
        claim.ModifiedDate = DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(review);
        await _claimRepository.UpdateAsync(claim, CancellationToken.None);
        await _reviewRepository.SaveChangesAsync();

        await _historyService.AddHistoryAsync(
            claimNumber: dto.ClaimNumber,
            oldStatus: "UnderReview",
            newStatus: "Rejected",
            changedBy: dto.ReviewerUserId,
            remarks: dto.RejectionReason);
    }
} 

