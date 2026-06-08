using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IInsureeService
    {
        Task<ApiResponse<InsureeResponseDTO>> CreateInsureeAsync(
            CreateInsureeDTO request,
            CancellationToken cancellationToken);

        Task<ApiResponse<InsureeResponseDTO>> GetInsureeByNumberAsync(
            string insureeNumber,
            CancellationToken cancellationToken);

        Task<ApiResponse<IEnumerable<InsureeResponseDTO>>> GetAllInsureesAsync(
            CancellationToken cancellationToken);

        Task<ApiResponse<InsureeResponseDTO>> UpdateInsureeAsync(
            UpdateInsureeDTO request,
            CancellationToken cancellationToken);
    }
}