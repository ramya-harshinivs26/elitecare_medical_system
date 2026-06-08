using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Interfaces
{

    public interface IClaimService
    {
        Task<ApiResponse<ClaimResponseDTO>>
            CreateClaimAsync(
                CreateClaimDTO request,
                CancellationToken cancellationToken);

        Task<ApiResponse<ClaimResponseDTO>>
            SubmitClaimAsync(
                string claimNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<ClaimResponseDTO>>
            GetClaimByNumberAsync(
                string claimNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
            GetClaimsByPolicyAsync(
                string policyNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
            GetClaimsByInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
            GetPendingClaimsAsync(
                CancellationToken cancellationToken);

        Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
            GetClaimsByCreatorAsync(
                string createdBy,
                CancellationToken cancellationToken);

        Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
            GetClaimsByHospitalAsync(
                string hospitalCode,
                CancellationToken cancellationToken);

        Task<ApiResponse<IReadOnlyList<ClaimResponseDTO>>>
            GetApprovedClaimsAsync(
                CancellationToken cancellationToken);
    }
}
