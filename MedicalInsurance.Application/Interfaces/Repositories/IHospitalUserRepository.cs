using MedicalInsurance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces.Repositories
{
    public interface IHospitalUserRepository
    {
        Task<HospitalUser?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<HospitalUser?> GetByUserIdAsync(string identityUserId, CancellationToken cancellationToken);
        Task<IEnumerable<HospitalUser>> GetByHospitalIdAsync(int hospitalId, CancellationToken cancellationToken);
        Task<IEnumerable<HospitalUser>> GetAllAsync(CancellationToken cancellationToken);
        Task<HospitalUser> AddAsync(HospitalUser hospitalUser, CancellationToken cancellationToken);
        Task UpdateAsync(HospitalUser hospitalUser, CancellationToken cancellationToken);
    }
}
