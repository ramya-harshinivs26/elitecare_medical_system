using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsuranceClaim.API.Controllers;

/// <summary>
/// Handles claim review operations.
/// </summary>
[ApiController]
[Route("api/claim-review")]
    public class ClaimReviewController : ControllerBase
    {
        private readonly IClaimReviewService _claimReviewService;
        private readonly ILogger<ClaimReviewController> _logger;

        public ClaimReviewController(
            IClaimReviewService claimReviewService,
            ILogger<ClaimReviewController> logger)
        {
            _claimReviewService = claimReviewService;
            _logger = logger;
        }

    /// <summary>
    /// Assigns a reviewer to a claim.
    /// </summary>
    [HttpPost("assign")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignClaim(
        [FromBody] AssignClaimReviewDTO dto)
    {
        _logger.LogInformation("Assigning claim {ClaimNumber} to reviewer {ReviewerUserId}", dto.ClaimNumber, dto.ReviewerUserId);
        try
        {
            await _claimReviewService.AssignClaimAsync(dto);

            _logger.LogInformation("Successfully assigned claim {ClaimNumber}", dto.ClaimNumber);
            return Ok(new
            {
                Message = "Claim assigned successfully."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to assign claim {ClaimNumber}", dto.ClaimNumber);
            throw;
        }
    }

    /// <summary>
    /// Starts review process.
    /// </summary>
    [HttpPost("start-review/{claimNumber}")]
    public async Task<IActionResult> StartReview(
        string claimNumber)
    {
        await _claimReviewService
            .StartReviewAsync(claimNumber);

        return Ok(new
        {
            Message = "Review started successfully."
        });
    }

    /// <summary>
    /// Recommends approval.
    /// </summary>
    [HttpPost("approve")]
    public async Task<IActionResult> Approve(
        [FromBody] ApproveClaimDTO dto)
    {
        await _claimReviewService
            .RecommendApprovalAsync(dto);

        return Ok(new
        {
            Message = "Claim recommended for approval."
        });
    }

    /// <summary>
    /// Recommends partial approval.
    /// </summary>
    [HttpPost("partial-approve")]
    public async Task<IActionResult> PartialApprove(
        [FromBody] PartialApproveClaimDTO dto)
    {
        await _claimReviewService
            .RecommendPartialApprovalAsync(dto);

        return Ok(new
        {
            Message =
                "Claim recommended for partial approval."
        });
    }



    /// <summary>
    /// Recommends rejection.
    /// </summary>
    [HttpPost("reject")]
    public async Task<IActionResult> Reject(
        [FromBody] RejectClaimDTO dto)
    {
        await _claimReviewService
            .RecommendRejectionAsync(dto);

        return Ok(new
        {
            Message = "Claim recommended for rejection."
        });
    }
}