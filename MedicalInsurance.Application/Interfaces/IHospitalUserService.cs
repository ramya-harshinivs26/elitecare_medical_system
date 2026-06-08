using MedicalInsurance.Application.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IHospitalUserService
    {
        Task<HospitalUserResponseDTO> GetHospitalUserByIdAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<HospitalUserResponseDTO>> GetUsersByHospitalIdAsync(int hospitalId, CancellationToken cancellationToken);
        Task<IEnumerable<HospitalUserResponseDTO>> GetAllHospitalUsersAsync(CancellationToken cancellationToken);
        Task<HospitalUserResponseDTO> CreateHospitalUserAsync(CreateHospitalUserDTO createHospitalUserDTO, CancellationToken cancellationToken);
    }
}
