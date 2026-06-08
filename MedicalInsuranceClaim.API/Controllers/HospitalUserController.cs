using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsuranceClaim.API.Controllers
{
    [Route("api/hospitals/{hospitalId}/users")]
    [ApiController]
    [Authorize(Roles = "InsuranceAdmin")]
    public class HospitalUserController : ControllerBase
    {
        private readonly IHospitalUserService _hospitalUserService;

        public HospitalUserController(IHospitalUserService hospitalUserService)
        {
            _hospitalUserService = hospitalUserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsersByHospitalId(int hospitalId, CancellationToken cancellationToken)
        {
            var users = await _hospitalUserService.GetUsersByHospitalIdAsync(hospitalId, cancellationToken);
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHospitalUser(int hospitalId, [FromBody] CreateHospitalUserDTO createHospitalUserDTO, CancellationToken cancellationToken)
        {
            if (hospitalId != createHospitalUserDTO.HospitalId)
                return BadRequest(new { message = "Hospital ID mismatch" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdUser = await _hospitalUserService.CreateHospitalUserAsync(createHospitalUserDTO, cancellationToken);
                return CreatedAtAction(nameof(GetUsersByHospitalId), new { hospitalId = createdUser.HospitalId }, createdUser);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
