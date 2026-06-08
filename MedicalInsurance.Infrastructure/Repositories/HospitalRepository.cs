using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Infrastructure.Repositories
{
    public class HospitalRepository : IHospitalRepository
    {
        private readonly MedicalInsuranceDbContext _dbContext;

        public HospitalRepository(MedicalInsuranceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Hospital?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Hospitals
                .FirstOrDefaultAsync(h => h.HospitalId == id, cancellationToken);
        }

        public async Task<Hospital?> GetByCodeAsync(string code, CancellationToken cancellationToken)
        {
            return await _dbContext.Hospitals
                .FirstOrDefaultAsync(h => h.HospitalCode == code, cancellationToken);
        }

        public async Task<Hospital?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await _dbContext.Hospitals
                .FirstOrDefaultAsync(h => h.Email == email, cancellationToken);
        }

        public async Task<Hospital?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken)
        {
            return await _dbContext.Hospitals
                .FirstOrDefaultAsync(h => h.RegistrationNumber == registrationNumber, cancellationToken);
        }

        public async Task<IEnumerable<Hospital>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Hospitals
                .ToListAsync(cancellationToken);
        }

        public async Task<Hospital> AddAsync(Hospital hospital, CancellationToken cancellationToken)
        {
            await _dbContext.Hospitals.AddAsync(hospital, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return hospital;
        }

        public async Task UpdateAsync(Hospital hospital, CancellationToken cancellationToken)
        {
            _dbContext.Hospitals.Update(hospital);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> GetCountAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Hospitals.CountAsync(cancellationToken);
        }
    }
}
