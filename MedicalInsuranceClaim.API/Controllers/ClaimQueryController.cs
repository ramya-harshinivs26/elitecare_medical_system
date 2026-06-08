using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsuranceClaim.API.Controllers;

/// <summary>
/// Handles claim query operations.
/// </summary>
[ApiController]
[Route("api/claim-query")]
public class ClaimQueryController : ControllerBase
{
    private readonly IClaimQueryService _claimQueryService;

    public ClaimQueryController(
        IClaimQueryService claimQueryService)
    {
        _claimQueryService = claimQueryService;
    }

    /// <summary>
    /// Raises a claim query.
    /// </summary>
    [HttpPost("raise")]
    public async Task<IActionResult> RaiseQuery(
        [FromBody] RaiseClaimQueryDTO dto)
    {
        await _claimQueryService
            .RaiseQueryAsync(dto);

        return Ok(new
        {
            Message = "Query raised successfully."
        });
    }

    /// <summary>
    /// Responds to a query.
    /// </summary>
    [HttpPost("respond")]
    public async Task<IActionResult> RespondQuery(
        [FromBody] RespondClaimQueryDTO dto)
    {
        await _claimQueryService
            .RespondQueryAsync(dto);

        return Ok(new
        {
            Message = "Query response submitted."
        });
    }

    /// <summary>
    /// Retrieves all queries for a claim.
    /// </summary>
    [HttpGet("{claimNumber}")]
    public async Task<IActionResult> GetQueries(
        string claimNumber)
    {
        var result =
            await _claimQueryService
                .GetByClaimNumberAsync(claimNumber);

        return Ok(result);
    }

    /// <summary>
    /// Retrieves all pending queries for the logged in user.
    /// </summary>
    [HttpGet("my-pending-queries")]
    public async Task<IActionResult> GetMyPendingQueries()
    {
        var userId = User.Identity?.Name ?? string.Empty;
        var result =
            await _claimQueryService
                .GetPendingQueriesForUserAsync(userId);

        return Ok(result);
    }
}