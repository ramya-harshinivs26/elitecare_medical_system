using MedicalInsurance.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolicyCategoryController : ControllerBase
    {
        private readonly MedicalInsuranceDbContext _context;

        public PolicyCategoryController(
            MedicalInsuranceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var data =
                await _context.PolicyCategories
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

            return Ok(data);
        }
    }
}