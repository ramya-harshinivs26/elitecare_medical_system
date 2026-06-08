using MedicalInsurance.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsuranceClaim.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LocalizationController : ControllerBase
{
    private readonly MedicalInsuranceDbContext _context;

    public LocalizationController(MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    [HttpGet("{culture}")]
    public async Task<IActionResult> GetResources(string culture)
    {
        // For simplicity, fallback to "en" if the requested culture doesn't have specific entries.
        // Actually, we'll just pull all entries for the requested culture.
        var resources = await _context.UIResources
            .Where(x => x.Culture == culture || x.Culture == "en")
            // Group by key to allow the requested culture to overwrite "en" if both exist
            .GroupBy(x => x.Key)
            .Select(g => g.OrderByDescending(x => x.Culture == culture ? 1 : 0).First())
            .ToDictionaryAsync(x => x.Key, x => x.Value);

        return Ok(resources);
    }
    [HttpPost("seed")]
    public async Task<IActionResult> SeedResources()
    {
        var defaultResources = new Dictionary<string, string>
        {
            {"Login", "Login"},
            {"Nav.BrandTitle", "Medical Claim System"},
            {"Nav.Home", "Home"},
            {"Nav.Profile", "Profile"},
            {"Nav.MedicalHistory", "Medical History"},
            {"Nav.PurchasePolicy", "Purchase Policy"},
            {"Nav.Dashboard", "Dashboard"},
            {"Nav.RespondQueries", "Respond Queries"},
            {"Nav.FileClaim", "File Claim"},
            {"Nav.ClaimReviews", "Claim Reviews"},
            {"Nav.Hospitals", "Hospitals"},
            {"Nav.Insurees", "Insurees"},
            {"Nav.ReviewClaims", "Review Claims"},
            {"Nav.ReportsAndSettles", "Reports & Settles"}
        };

        foreach (var res in defaultResources)
        {
            if (!await _context.UIResources.AnyAsync(r => r.Key == res.Key && r.Culture == "en"))
            {
                _context.UIResources.Add(new MedicalInsurance.Domain.Entities.UIResource
                {
                    Key = res.Key,
                    Value = res.Value,
                    Culture = "en"
                });
            }
        }
        await _context.SaveChangesAsync();
        return Ok("Seeded successfully");
    }
}
