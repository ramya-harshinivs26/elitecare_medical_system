/*using MedicalInsurance.Application.DTOs;

namespace MedicalInsurance.Application.Interfaces.Services
{
    /// <summary>
    /// Manages claim status history and audit trail operations.
    /// Every claim workflow transition must be recorded.
    /// </summary>
    public interface IClaimStatusHistoryService
    {
        /// <summary>
        /// Creates a new claim status history record.
        /// </summary>
        /// <param name="claimNumber">Claim number.</param>
        /// <param name="oldStatus">Previous claim status.</param>
        /// <param name="newStatus">Current claim status.</param>
        /// <param name="changedBy">User who changed the status.</param>
        /// <param name="remarks">Optional remarks.</param>
        /// <returns>Task.</returns>
        Task AddHistoryAsync(
            string claimNumber,
            string oldStatus,
            string newStatus,
            string changedBy,
            string? remarks = null);

        /// <summary>
        /// Retrieves complete status history for a claim.
        /// </summary>
        /// <param name="claimNumber">Claim number.</param>
        /// <returns>Status history records.</returns>
        Task<ClaimStatusHistoryDTO>
            GetByClaimNumberAsync(string claimNumber);

        /// <summary>
        /// Retrieves a status history record by identifier.
        /// </summary>
        /// <param name="claimStatusHistoryId">
        /// Claim status history identifier.
        /// </param>
        /// <returns>Status history record.</returns>
        Task<ClaimStatusHistoryDTO?>
            GetByIdAsync(int claimStatusHistoryId);

        /// <summary>
        /// Retrieves the latest status history entry for a claim.
        /// </summary>
        /// <param name="claimNumber">Claim number.</param>
        /// <returns>Latest status history entry.</returns>
        Task<ClaimStatusHistoryDTO?>
            GetLatestStatusAsync(string claimNumber);
    }
}*/


using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs;

namespace MedicalInsurance.Application.Interfaces;

public interface IClaimStatusHistoryService
{
    Task AddHistoryAsync(
        string claimNumber,
        string oldStatus,
        string newStatus,
        string changedBy,
        string remarks);

    Task<IEnumerable<ClaimStatusHistoryDTO>>
        GetByClaimNumberAsync(string claimNumber);
}