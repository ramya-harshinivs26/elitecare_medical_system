using MedicalInsurance.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace MedicalInsurance.API.Controllers
{
    /// <summary>
    /// Provides master data used throughout the application.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MasterController : ControllerBase
    {
        /// <summary>
        /// Gets all identity proof types.
        /// </summary>
        [HttpGet("identity-proof-types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetIdentityProofTypes()
        {
            var values =
                Enum.GetNames(typeof(IdentityProofType));

            return Ok(values);
        }

        /// <summary>
        /// Gets all gender types.
        /// </summary>
        [HttpGet("genders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetGenders()
        {
            var values =
                Enum.GetNames(typeof(Gender));

            return Ok(values);
        }

        /// <summary>
        /// Gets all blood groups.
        /// </summary>
        [HttpGet("blood-types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetBloodTypes()
        {
            var values =
                Enum.GetNames(typeof(BloodType));

            return Ok(values);
        }

        /// <summary>
        /// Gets all marital statuses.
        /// </summary>
        [HttpGet("marital-statuses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetMaritalStatuses()
        {
            var values =
                Enum.GetNames(typeof(MaritalStatus));

            return Ok(values);
        }

        /// <summary>
        /// Gets all policy statuses.
        /// </summary>
        [HttpGet("policy-statuses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetPolicyStatuses()
        {
            var values =
                Enum.GetNames(typeof(PolicyStatus));

            return Ok(values);
        }
    }
}