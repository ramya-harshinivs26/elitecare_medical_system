using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsuranceClaim.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HospitalController : ControllerBase
    {
        private readonly IHospitalService _hospitalService;

        public HospitalController(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHospitals(CancellationToken cancellationToken)
        {
            var hospitals = await _hospitalService.GetAllHospitalsAsync(cancellationToken);
            return Ok(hospitals);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHospitalById(int id, CancellationToken cancellationToken)
        {
            try
            {
                var hospital = await _hospitalService.GetHospitalByIdAsync(id, cancellationToken);
                return Ok(hospital);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> CreateHospital([FromBody] CreateHospitalDTO createHospitalDTO, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdHospital = await _hospitalService.CreateHospitalAsync(createHospitalDTO, cancellationToken);
                return CreatedAtAction(nameof(GetHospitalById), new { id = createdHospital.HospitalId }, createdHospital);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "InsuranceAdmin")]
        public async Task<IActionResult> UpdateHospital(int id, [FromBody] UpdateHospitalDTO updateHospitalDTO, CancellationToken cancellationToken)
        {
            if (id != updateHospitalDTO.HospitalId)
                return BadRequest(new { message = "Hospital ID mismatch" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedHospital = await _hospitalService.UpdateHospitalAsync(updateHospitalDTO, cancellationToken);
                return Ok(updatedHospital);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
