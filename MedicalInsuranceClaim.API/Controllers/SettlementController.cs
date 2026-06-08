using MedicalInsurance.Application.DTOs.Settlement;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "InsuranceAdmin,Finance")]
public class SettlementController : ControllerBase
{
    private readonly ISettlementService _settlementService;

    public SettlementController(ISettlementService settlementService)
    {
        _settlementService = settlementService;
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessSettlement([FromBody] ProcessSettlementDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var processedBy = User.Identity?.Name ?? "System";
        var result = await _settlementService.ProcessSettlementAsync(dto, processedBy);

        if (result.Success)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpGet("{claimNumber}")]
    public async Task<IActionResult> GetSettlement(string claimNumber)
    {
        var result = await _settlementService.GetSettlementByClaimIdAsync(claimNumber);

        if (result.Success)
            return Ok(result);

        return NotFound(result);
    }
}
