using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolicyPlanController : ControllerBase
    {
        private readonly IPolicyManagementService _policyManagementService;

        public PolicyPlanController(IPolicyManagementService policyManagementService)
        {
            _policyManagementService = policyManagementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] bool onlyActive = true,
            CancellationToken cancellationToken = default)
        {
            var response = await _policyManagementService.GetLatestPolicyPlansAsync(onlyActive, cancellationToken);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            string id,
            CancellationToken cancellationToken = default)
        {
            var response = await _policyManagementService.GetPolicyPlanByIdAsync(id, cancellationToken);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> Create(
            [FromBody] CreatePolicyPlanDTO dto,
            CancellationToken cancellationToken = default)
        {
            var response = await _policyManagementService.CreatePlanAsync(dto, cancellationToken);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPut]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> Update(
            [FromBody] UpdatePolicyPlanDTO dto,
            CancellationToken cancellationToken = default)
        {
            var response = await _policyManagementService.UpdatePlanAsync(dto, cancellationToken);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPatch("{id}/toggle-status")]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> ToggleStatus(
            string id,
            CancellationToken cancellationToken = default)
        {
            var result = await _policyManagementService.TogglePlanStatusAsync(id, cancellationToken);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("categories")]
        [Authorize]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken = default)
        {
            var result = await _policyManagementService.GetCategoriesAsync(cancellationToken);
            return Ok(result);
        }

        [HttpPost("categories")]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CreatePolicyCategoryDTO dto, 
            CancellationToken cancellationToken = default)
        {
            var result = await _policyManagementService.CreateCategoryAsync(dto, cancellationToken);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("subcategories")]
        [Authorize]
        public async Task<IActionResult> GetSubCategories(CancellationToken cancellationToken = default)
        {
            var result = await _policyManagementService.GetSubCategoriesAsync(cancellationToken);
            return Ok(result);
        }

        [HttpPost("subcategories")]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> CreateSubCategory(
            [FromBody] CreatePolicySubCategoryDTO dto, 
            CancellationToken cancellationToken = default)
        {
            var result = await _policyManagementService.CreateSubCategoryAsync(dto, cancellationToken);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }
    }
}