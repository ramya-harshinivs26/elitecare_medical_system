using MedicalInsurance.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolicySubCategoryController : ControllerBase
    {
        private readonly MedicalInsuranceDbContext _context;

        public PolicySubCategoryController(
            MedicalInsuranceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var data =
                await _context.PolicySubCategories
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

            return Ok(data);
        }
    }
}