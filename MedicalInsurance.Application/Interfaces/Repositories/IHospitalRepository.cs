using MedicalInsurance.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces.Repositories
{
    public interface IHospitalRepository
    {
        Task<Hospital?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Hospital?> GetByCodeAsync(string code, CancellationToken cancellationToken);
        Task<Hospital?> GetByEmailAsync(string email, CancellationToken cancellationToken);
        Task<Hospital?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken);
        Task<IEnumerable<Hospital>> GetAllAsync(CancellationToken cancellationToken);
        Task<Hospital> AddAsync(Hospital hospital, CancellationToken cancellationToken);
        Task UpdateAsync(Hospital hospital, CancellationToken cancellationToken);

        /// <summary>
        /// Returns the total number of hospitals ever created (used for sequential code generation).
        /// </summary>
        Task<int> GetCountAsync(CancellationToken cancellationToken);
    }
}
