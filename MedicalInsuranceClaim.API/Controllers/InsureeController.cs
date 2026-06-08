using Microsoft.AspNetCore.Mvc;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Common;
using Microsoft.AspNetCore.Identity;
using MedicalInsurance.Domain.Entities;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace MedicalInsurance.API.Controllers
{
    /// <summary>
    /// Controller for managing insurees, providing endpoints to create new insurees
    /// and retrieve existing ones by their unique insuree number.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class InsureeController : ControllerBase
    {
        private readonly IInsureeService _insureeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public InsureeController(
            IInsureeService insureeService,
            UserManager<ApplicationUser> userManager)
        {
            _insureeService = insureeService;
            _userManager = userManager;
        }

        /// <summary>
        /// Creates a new insuree.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateInsuree(
            [FromBody] CreateInsureeDTO request,
            CancellationToken cancellationToken)
        {
            var response = await _insureeService
                .CreateInsureeAsync(
                    request,
                    cancellationToken);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return CreatedAtAction(
                nameof(GetInsureeByNumber),
                new
                {
                    insureeNumber =
                        response.Data?.InsureeNumber
                },
                response);
        }

        [Authorize]
        [HttpPost("link-profile")]
        public async Task<IActionResult> LinkProfile(
            [FromBody] CreateInsureeDTO request,
            CancellationToken cancellationToken)
        {
            var userEmail = User.FindFirstValue("unique_name") ?? User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail)) return Unauthorized("User email claim not found.");

            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null) return NotFound("User not found.");

            if (!string.IsNullOrEmpty(user.InsureeNumber))
            {
                return BadRequest(new ApiResponse<InsureeResponseDTO>(false, "Profile is already linked to this account.", null));
            }

            // Force the profile to be created using the logged-in user's email
            request.Email = userEmail;

            // Create the insuree
            var createResponse = await _insureeService.CreateInsureeAsync(request, cancellationToken);
            if (!createResponse.Success || createResponse.Data == null)
            {
                return BadRequest(createResponse);
            }

            // Link to user
            user.InsureeNumber = createResponse.Data.InsureeNumber;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return StatusCode(500, new ApiResponse<InsureeResponseDTO>(false, "Failed to link profile to user account.", null));
            }

            return Ok(createResponse);
        }

        /// <summary>
        /// Gets an insuree by insuree number.
        /// </summary>
        [HttpGet("{insureeNumber}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInsureeByNumber(
            string insureeNumber,
            CancellationToken cancellationToken)
        {
            var response = await _insureeService
                .GetInsureeByNumberAsync(
                    insureeNumber,
                    cancellationToken);

            if (!response.Success)
            {
                return NotFound(response);
            }

            return Ok(response);
        }

        /// <summary>
        /// Gets all registered insurees.
        /// </summary>
        [HttpGet("all")]
        [Authorize(Roles = "InsuranceAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllInsurees(CancellationToken cancellationToken)
        {
            var response = await _insureeService.GetAllInsureesAsync(cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Updates an existing insuree's profile.
        /// </summary>
        [HttpPut("{insureeNumber}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateInsuree(
            string insureeNumber,
            [FromBody] UpdateInsureeDTO request,
            CancellationToken cancellationToken)
        {
            if (insureeNumber != request.InsureeNumber)
            {
                return BadRequest(new ApiResponse<InsureeResponseDTO>(false, "Insuree number mismatch.", null));
            }

            var response = await _insureeService.UpdateInsureeAsync(request, cancellationToken);

            if (!response.Success)
            {
                if (response.Message == "Insuree not found.")
                    return NotFound(response);
                
                return BadRequest(response);
            }

            return Ok(response);
        }
    }
}