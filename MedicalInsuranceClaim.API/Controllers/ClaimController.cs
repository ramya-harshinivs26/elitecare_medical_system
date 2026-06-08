using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers
{
    [ApiController]
    [Route("api/claims")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;
        private readonly ILogger<ClaimsController> _logger;

        public ClaimsController(
            IClaimService claimService,
            ILogger<ClaimsController> logger)
        {
            _claimService = claimService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClaim(
            [FromBody] CreateClaimDTO request,
            CancellationToken cancellationToken)
        {
            var hospitalCode = User.Claims.FirstOrDefault(c => c.Type == "HospitalCode")?.Value;
            var hospitalName = User.Claims.FirstOrDefault(c => c.Type == "HospitalName")?.Value;

            if (!string.IsNullOrEmpty(hospitalCode))
            {
                // ALWAYS enforce the system-generated hospital code, overriding any user input
                request.HospitalCode = hospitalCode;
            }

            if (!string.IsNullOrEmpty(hospitalName) && string.IsNullOrEmpty(request.HospitalName))
            {
                request.HospitalName = hospitalName;
            }

            _logger.LogInformation("Received request to create a new claim for policy {PolicyNumber}", request.PolicyNumber);
            try
            {
                var result =
                    await _claimService
                        .CreateClaimAsync(
                            request,
                            cancellationToken);

                _logger.LogInformation("Successfully created claim for policy {PolicyNumber}", request.PolicyNumber);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create claim for policy {PolicyNumber}", request.PolicyNumber);
                throw;
            }
        }

        [HttpPost("{claimNumber}/submit")]
        public async Task<IActionResult> SubmitClaim(
            string claimNumber,
            CancellationToken cancellationToken)
        {
            var result =
                await _claimService
                    .SubmitClaimAsync(
                        claimNumber,
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("{claimNumber}")]
        public async Task<IActionResult> GetClaim(
            string claimNumber,
            CancellationToken cancellationToken)
        {
            var result =
                await _claimService
                    .GetClaimByNumberAsync(
                        claimNumber,
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("policy/{policyNumber}")]
        public async Task<IActionResult> GetByPolicy(
            string policyNumber,
            CancellationToken cancellationToken)
        {
            var result =
                await _claimService
                    .GetClaimsByPolicyAsync(
                        policyNumber,
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("insuree/{insureeNumber}")]
        public async Task<IActionResult> GetByInsuree(
            string insureeNumber,
            CancellationToken cancellationToken)
        {
            var result =
                await _claimService
                    .GetClaimsByInsureeAsync(
                        insureeNumber,
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingClaims(
            CancellationToken cancellationToken)
        {
            var result =
                await _claimService
                    .GetPendingClaimsAsync(
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("my-claims")]
        public async Task<IActionResult> GetMyClaims(
            CancellationToken cancellationToken)
        {
            var hospitalCode = User.Claims.FirstOrDefault(c => c.Type == "HospitalCode")?.Value;
            if (!string.IsNullOrEmpty(hospitalCode))
            {
                var hospitalResult = await _claimService.GetClaimsByHospitalAsync(hospitalCode, cancellationToken);
                return Ok(hospitalResult);
            }

            var insureeNumber = User.Claims.FirstOrDefault(c => c.Type == "InsureeNumber")?.Value;
            if (!string.IsNullOrEmpty(insureeNumber))
            {
                var insureeResult = await _claimService.GetClaimsByInsureeAsync(insureeNumber, cancellationToken);
                return Ok(insureeResult);
            }

            // Fallback to creator ID
            var userId = User.Identity?.Name ?? User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value ?? string.Empty;

            var result =
                await _claimService
                    .GetClaimsByCreatorAsync(
                        userId,
                        cancellationToken);

            return Ok(result);
        }

        [HttpGet("approved")]
        public async Task<IActionResult> GetApprovedClaims(
            CancellationToken cancellationToken)
        {
            var result =
                await _claimService
                    .GetApprovedClaimsAsync(
                        cancellationToken);

            return Ok(result);
        }
    }
}