using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    ///<summary>
    ///Stores the policies purchased by the customers/insurees
    /// </summary>
    public class CustomerPolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public CustomerPolicyController(
            IPolicyService policyService)
        {
            _policyService = policyService;
        }

        /// <summary>
        /// Purchase Policy
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePolicy(
            [FromBody] CreateCustomerPolicyDTO request,
            CancellationToken cancellationToken)
        {
            var response =
                await _policyService.CreatePolicyAsync(
                    request,
                    cancellationToken);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return CreatedAtAction(
                nameof(GetPolicyByNumber),
                new
                {
                    policyNumber =
                        response.Data?.PolicyNumber
                },
                response);
        }

        /// <summary>
        /// Search Policy
        /// </summary>
        [HttpGet("{policyNumber}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPolicyByNumber(
            string policyNumber,
            CancellationToken cancellationToken)
        {
            var response =
                await _policyService.GetPolicyByNumberAsync(
                    policyNumber,
                    cancellationToken);

            if (!response.Success)
            {
                return NotFound(response);
            }

            return Ok(response);
        }

        /// <summary>
        /// Get Policies by Insuree
        /// </summary>
        [HttpGet("Insuree/{insureeNumber}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPoliciesByInsuree(
            string insureeNumber,
            CancellationToken cancellationToken)
        {
            var response =
                await _policyService.GetPoliciesByInsureeAsync(
                    insureeNumber,
                    cancellationToken);

            if (!response.Success || response.Data == null || !response.Data.Any())
            {
                return NotFound(response);
            }

            return Ok(response);
        }

        /// <summary>
        /// Approve Pending Policy
        /// </summary>
        [HttpPut("{policyNumber}/approve")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ApprovePolicy(
            string policyNumber,
            CancellationToken cancellationToken)
        {
            var response = await _policyService.ApprovePolicyAsync(policyNumber, cancellationToken);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }

        /// <summary>
        /// Get Pending Policies
        /// </summary>
        [HttpGet("Pending")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingPolicies(
            CancellationToken cancellationToken)
        {
            var response = await _policyService.GetPendingPoliciesAsync(cancellationToken);
            return Ok(response);
        }
    }
}