using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsuranceClaim.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MedicalHistoryController : ControllerBase
{
    private readonly IMedicalHistoryService _service;

    public MedicalHistoryController(
        IMedicalHistoryService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult>
        CreateMedicalHistory(
            CreateMedicalHistoryDTO request,
            CancellationToken cancellationToken)
    {
        var result =
            await _service.CreateMedicalHistoryAsync(
                request,
                cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("{insureeNumber}")]
    public async Task<IActionResult>
        GetMedicalHistory(
            string insureeNumber,
            CancellationToken cancellationToken)
    {
        var result =
            await _service
                .GetMedicalHistoryByInsureeAsync(
                    insureeNumber,
                    cancellationToken);

        return Ok(result);
    }
}