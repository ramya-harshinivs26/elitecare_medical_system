using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.ClaimReview;

namespace MedicalInsurance.Application.Interfaces;

/// <summary>
/// Interface for claim query service to raise and respond to the queries created.
/// </summary>
public interface IClaimQueryService
{
    Task RaiseQueryAsync(
        RaiseClaimQueryDTO dto);

    Task RespondQueryAsync(
        RespondClaimQueryDTO dto);

    Task<IEnumerable<ClaimQueryDTO>>
        GetByClaimNumberAsync(
            string claimNumber);

    Task<IEnumerable<PendingClaimQueryDTO>>
        GetPendingQueriesForUserAsync(string userId);
}