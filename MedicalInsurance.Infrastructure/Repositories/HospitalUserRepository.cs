using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Infrastructure.Repositories
{
    public class HospitalUserRepository : IHospitalUserRepository
    {
        private readonly MedicalInsuranceDbContext _dbContext;

        public HospitalUserRepository(MedicalInsuranceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<HospitalUser?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.HospitalUsers
                .Include(hu => hu.Hospital)
                .FirstOrDefaultAsync(hu => hu.HospitalUserId == id, cancellationToken);
        }

        public async Task<HospitalUser?> GetByUserIdAsync(string identityUserId, CancellationToken cancellationToken)
        {
            return await _dbContext.HospitalUsers
                .Include(hu => hu.Hospital)
                .FirstOrDefaultAsync(hu => hu.UserId == identityUserId, cancellationToken);
        }

        public async Task<IEnumerable<HospitalUser>> GetByHospitalIdAsync(int hospitalId, CancellationToken cancellationToken)
        {
            return await _dbContext.HospitalUsers
                .Include(hu => hu.Hospital)
                .Where(hu => hu.HospitalId == hospitalId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<HospitalUser>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.HospitalUsers
                .Include(hu => hu.Hospital)
                .ToListAsync(cancellationToken);
        }

        public async Task<HospitalUser> AddAsync(HospitalUser hospitalUser, CancellationToken cancellationToken)
        {
            await _dbContext.HospitalUsers.AddAsync(hospitalUser, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return hospitalUser;
        }

        public async Task UpdateAsync(HospitalUser hospitalUser, CancellationToken cancellationToken)
        {
            _dbContext.HospitalUsers.Update(hospitalUser);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
