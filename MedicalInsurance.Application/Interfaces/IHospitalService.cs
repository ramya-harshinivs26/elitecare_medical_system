using MedicalInsurance.Application.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IHospitalService
    {
        Task<HospitalResponseDTO> GetHospitalByIdAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<HospitalResponseDTO>> GetAllHospitalsAsync(CancellationToken cancellationToken);
        Task<HospitalResponseDTO> CreateHospitalAsync(CreateHospitalDTO createHospitalDTO, CancellationToken cancellationToken);
        Task<HospitalResponseDTO> UpdateHospitalAsync(UpdateHospitalDTO updateHospitalDTO, CancellationToken cancellationToken);
    }
}
