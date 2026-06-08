using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTOs.Settlement;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces;

public interface ISettlementService
{
    Task<ApiResponse<SettlementResponseDTO>> ProcessSettlementAsync(ProcessSettlementDTO dto, string processedBy);
    Task<ApiResponse<SettlementResponseDTO>> GetSettlementByClaimIdAsync(string claimNumber);
}
