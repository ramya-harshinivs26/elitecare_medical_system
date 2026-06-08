using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers
{
    [ApiController]
    [Route("api/claim-documents")]
    /// <summary>
    /// Controller for handling claim document operations such as uploading 
    /// and retrieving documents related to insurance claims.
    /// </summary>
    public class ClaimDocumentController
        : ControllerBase
    {
        private readonly IClaimDocumentService
            _documentService;

        public ClaimDocumentController(
            IClaimDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
           [FromFormAttribute] UploadClaimDocumentDTO request,
            CancellationToken cancellationToken)
        {
            var result =
                await _documentService
             .UploadDocumentAsync(      
                   request,
                  cancellationToken);

            return Ok(result);
        }

        [HttpGet("{claimNumber}")]
        public async Task<IActionResult> GetDocuments(
            string claimNumber,
            CancellationToken cancellationToken)
        {
            var result =
                await _documentService
                    .GetDocumentsAsync(
                        claimNumber,
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("download/{claimDocumentId}")]
        public async Task<IActionResult> Download(
     int claimDocumentId,
     CancellationToken cancellationToken)
        {
            var file =
                await _documentService
                    .DownloadAsync(
                        claimDocumentId,
                        cancellationToken);

            return File(
                file.FileContent,
                file.ContentType,
                file.FileName);
        }

        [HttpDelete("{claimDocumentId}")]
        public async Task<IActionResult> DeleteDocument(
            int claimDocumentId,
            CancellationToken cancellationToken)
        {
            var result =
                await _documentService.DeleteAsync(claimDocumentId, cancellationToken);

            return Ok(result);
        }
    }
}