using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsuranceClaim.API.Controllers;

/// <summary>
/// Handles document verification operations.
/// </summary>
[ApiController]
[Route("api/document-verification")]
public class DocumentVerificationController
    : ControllerBase
{
    private readonly IDocumentVerificationService
        _documentVerificationService;

    public DocumentVerificationController(
        IDocumentVerificationService
            documentVerificationService)
    {
        _documentVerificationService =
            documentVerificationService;
    }

    /// <summary>
    /// Verifies a claim document.
    /// </summary>
    [HttpPost("verify")]
    public async Task<IActionResult> VerifyDocument(
        [FromBody] DocumentVerificationDTO dto, CancellationToken cancellationToken)
    {
        await _documentVerificationService
            .VerifyDocumentAsync(dto, cancellationToken);

        return Ok(new
        {
            Message =
                "Document verified successfully."
        });
    }

    /// <summary>
    /// Gets verification details by claim document.
    /// </summary>
    [HttpGet("document/{claimDocumentId:int}")]
    public async Task<IActionResult>
        GetVerificationByDocument(
            int claimDocumentId)
    {
        var result =
            await _documentVerificationService
                .GetByClaimDocumentIdAsync(
                    claimDocumentId);

        return Ok(result);
    }

    /// <summary>
    /// Gets all document verifications
    /// belonging to a claim.
    /// </summary>
    [HttpGet("{claimNumber}")]
    public async Task<IActionResult>
        GetByClaimNumber(
            string claimNumber)
    {
        var result =
            await _documentVerificationService
                .GetByClaimNumberAsync(
                    claimNumber);

        return Ok(result);
    }
}