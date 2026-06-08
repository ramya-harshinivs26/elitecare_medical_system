using MedicalInsurance.Application.DTOs.Reporting;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalInsurance.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public ReportRepository(MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    public async Task<List<MonthlyClaimReportDTO>> GetMonthlyClaimsSummaryAsync(ReportFilterDTO filter)
    {
        var query = _context.Claims
            .Include(c => c.CustomerPolicy)
                .ThenInclude(p => p.PolicyPlan)
                    .ThenInclude(plan => plan.PolicyCategory)
            .AsNoTracking()
            .AsQueryable();

        if (filter.StartDate.HasValue)
            query = query.Where(c => c.AdmissionDate >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
        {
            var endOfDay = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(c => c.AdmissionDate <= endOfDay);
        }

        if (!string.IsNullOrEmpty(filter.ClaimStatus))
        {
            if (System.Enum.TryParse<MedicalInsuranceClaim.Domain.Enums.ClaimStatus>(filter.ClaimStatus, out var statusEnum))
            {
                query = query.Where(c => c.ClaimStatus == statusEnum);
            }
        }

        if (!string.IsNullOrEmpty(filter.PolicyCategoryName))
        {
            query = query.Where(c => c.CustomerPolicy.PolicyPlan.PolicyCategory.CategoryName == filter.PolicyCategoryName);
        }

        if (!string.IsNullOrEmpty(filter.PolicyPlanName))
        {
            query = query.Where(c => c.CustomerPolicy.PolicyPlan.PlanName == filter.PolicyPlanName);
        }

        var results = await query.Select(c => new MonthlyClaimReportDTO
        {
            ClaimNumber = c.ClaimNumber,
            PolicyNumber = c.PolicyNumber,
            InsureeNumber = c.InsureeNumber,
            ClaimDate = c.AdmissionDate,
            ClaimAmount = c.ClaimAmount,
            ApprovedAmount = c.Settlement != null ? c.Settlement.SettlementAmount : 0,
            ClaimStatus = c.ClaimStatus.ToString(),
            PolicyCategoryName = c.CustomerPolicy.PolicyPlan.PolicyCategory.CategoryName,
            PolicyPlanName = c.CustomerPolicy.PolicyPlan.PlanName
        }).ToListAsync();

        return results;
    }

    public async Task<List<MonthlySettlementReportDTO>> GetMonthlySettlementsSummaryAsync(ReportFilterDTO filter)
    {
        var query = _context.Settlements
            .Include(s => s.Claim)
                .ThenInclude(c => c.CustomerPolicy)
                    .ThenInclude(p => p.PolicyPlan)
                        .ThenInclude(plan => plan.PolicyCategory)
            .AsNoTracking()
            .AsQueryable();

        if (filter.StartDate.HasValue)
            query = query.Where(s => s.SettlementDate >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
        {
            var endOfDay = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(s => s.SettlementDate <= endOfDay);
        }

        if (!string.IsNullOrEmpty(filter.SettlementStatus))
        {
            if (System.Enum.TryParse<MedicalInsurance.Domain.Enums.SettlementStatus>(filter.SettlementStatus, out var statusEnum))
            {
                query = query.Where(s => s.SettlementStatus == statusEnum);
            }
        }

        if (!string.IsNullOrEmpty(filter.PolicyCategoryName))
        {
            query = query.Where(s => s.Claim.CustomerPolicy.PolicyPlan.PolicyCategory.CategoryName == filter.PolicyCategoryName);
        }

        if (!string.IsNullOrEmpty(filter.PolicyPlanName))
        {
            query = query.Where(s => s.Claim.CustomerPolicy.PolicyPlan.PlanName == filter.PolicyPlanName);
        }

        var results = await query.Select(s => new MonthlySettlementReportDTO
        {
            SettlementNumber = s.SettlementNumber,
            ClaimNumber = s.ClaimNumber,
            PolicyNumber = s.PolicyNumber,
            SettlementAmount = s.SettlementAmount,
            SettlementDate = s.SettlementDate,
            SettlementStatus = s.SettlementStatus.ToString(),
            PolicyCategoryName = s.Claim.CustomerPolicy.PolicyPlan.PolicyCategory.CategoryName,
            PolicyPlanName = s.Claim.CustomerPolicy.PolicyPlan.PlanName
        }).ToListAsync();

        return results;
    }

    public async Task<DashboardMetricsDTO> GetDashboardMetricsAsync()
    {
        var claims = await _context.Claims.Include(c => c.ClaimReviews).AsNoTracking().ToListAsync();
        var settlements = await _context.Settlements.AsNoTracking().ToListAsync();

        var approvedClaims = claims.Where(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved).ToList();
        var partiallyApprovedClaims = claims.Where(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.PartiallyApproved).ToList();

        decimal totalApprovedAmount = approvedClaims.Sum(c => c.ClaimReviews.OrderByDescending(r => r.ReviewDate).FirstOrDefault()?.ApprovedAmount ?? c.ClaimAmount);
        decimal totalPartiallyApprovedAmount = partiallyApprovedClaims.Sum(c => c.ClaimReviews.OrderByDescending(r => r.ReviewDate).FirstOrDefault()?.ApprovedAmount ?? 0);
        decimal totalSettlementAmount = settlements.Where(s => s.SettlementStatus == MedicalInsurance.Domain.Enums.SettlementStatus.Processed).Sum(s => s.SettlementAmount);

        // Home dashboard aggregates
        var totalInsurees = await _context.Insurees.AsNoTracking().CountAsync();
        var activePolicies = await _context.CustomerPolicies
            .AsNoTracking()
            .CountAsync(p => p.PolicyStatus == MedicalInsurance.Domain.Enums.PolicyStatus.Active);
        var totalHospitals = await _context.Hospitals.AsNoTracking().CountAsync(h => h.IsActive);
        var processedSettlements = settlements.Count(s => s.SettlementStatus == MedicalInsurance.Domain.Enums.SettlementStatus.Processed);

        // Pending settlements = approved claims that do not yet have a settlement record
        var approvedClaimNumbers = claims
            .Where(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved)
            .Select(c => c.ClaimNumber)
            .ToHashSet();
        var settledClaimNumbers = settlements.Select(s => s.ClaimNumber).ToHashSet();
        var pendingSettlements = approvedClaimNumbers.Count(cn => !settledClaimNumbers.Contains(cn));

        return new DashboardMetricsDTO
        {
            // Existing financial metrics
            TotalClaimsSubmitted = claims.Count,
            TotalClaimsApproved = approvedClaims.Count,
            TotalClaimsPartiallyApproved = partiallyApprovedClaims.Count,
            TotalClaimsRejected = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Rejected),
            TotalClaimsPending = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Submitted),

            TotalSettlementAmount = totalSettlementAmount,
            TotalApprovedAmount = totalApprovedAmount,
            TotalPartiallyApprovedAmount = totalPartiallyApprovedAmount,
            TotalOutstandingAmount = (totalApprovedAmount + totalPartiallyApprovedAmount) - totalSettlementAmount,
            AverageSettlementAmount = settlements.Any(s => s.SettlementStatus == MedicalInsurance.Domain.Enums.SettlementStatus.Processed)
                ? settlements.Where(s => s.SettlementStatus == MedicalInsurance.Domain.Enums.SettlementStatus.Processed).Average(s => s.SettlementAmount)
                : 0,

            // Business Overview
            TotalInsurees = totalInsurees,
            ActivePolicies = activePolicies,
            TotalClaims = claims.Count,
            TotalHospitals = totalHospitals,
            TotalSettlements = processedSettlements,

            // Claims Lifecycle per status
            DraftClaims = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Draft),
            SubmittedClaims = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Submitted),
            UnderReviewClaims = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.UnderReview),
            QueryRaisedClaims = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.QueryRaised),
            ApprovedClaims = approvedClaims.Count,
            PartiallyApprovedClaims = partiallyApprovedClaims.Count,
            RejectedClaims = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Rejected),
            SettledClaims = claims.Count(c => c.ClaimStatus == MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Settled),

            // Pending Actions
            PendingSettlements = pendingSettlements
        };
    }

    public async Task<List<MonthlyClaimReportDTO>> GetClaimsByStatusAsync(string status)
    {
        var filter = new ReportFilterDTO { ClaimStatus = status };
        return await GetMonthlyClaimsSummaryAsync(filter);
    }
}
