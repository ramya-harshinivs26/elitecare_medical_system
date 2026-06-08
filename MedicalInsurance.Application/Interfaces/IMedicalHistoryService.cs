using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{

    public interface IMedicalHistoryService
    {
        
        
        Task<ApiResponse<MedicalHistoryResponseDTO>>
        CreateMedicalHistoryAsync(
            CreateMedicalHistoryDTO request,
            CancellationToken cancellationToken);


        Task<ApiResponse<List<MedicalHistoryResponseDTO>>>
            GetMedicalHistoryByInsureeAsync(
                string insureeNumber,
                CancellationToken cancellationToken);

        Task<ApiResponse<MedicalHistoryResponseDTO>>
            GetMedicalHistoryByIdAsync(
                int medicalHistoryId,
                CancellationToken cancellationToken);
    }
}
