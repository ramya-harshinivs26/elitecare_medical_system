using MedicalInsurance.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Application.Common;
namespace MedicalInsurance.Application.Interfaces
{
public interface IClaimDocumentService
{
      Task<ApiResponse<ClaimDocumentResponseDTO>>
            UploadDocumentAsync(
                UploadClaimDocumentDTO request,
                CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ClaimDocumentResponseDTO>>
        GetDocumentsAsync(
            string claimNumber,
            CancellationToken cancellationToken = default);

        Task<ClaimDocumentDownloadDTO>
       DownloadAsync(
           int claimDocumentId,
           CancellationToken cancellationToken);

        Task<ApiResponse<string>>
            DeleteAsync(
                int claimDocumentId,
                CancellationToken cancellationToken);
    }
}


