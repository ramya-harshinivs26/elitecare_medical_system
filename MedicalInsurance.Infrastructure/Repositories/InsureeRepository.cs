using Microsoft.EntityFrameworkCore;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;

namespace MedicalInsurance.Infrastructure.Repositories
{
    public class InsureeRepository : IInsureeRepository
    {
        private readonly MedicalInsuranceDbContext _context;

        public InsureeRepository(
            MedicalInsuranceDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            InsureeEntity insuree)
        {
            await _context.Insurees.AddAsync(insuree);

            await _context.SaveChangesAsync();
        }

        public async Task<InsureeEntity?> GetByEmailAsync(
            string email)
        {
            return await _context.Insurees
                .FirstOrDefaultAsync(x =>
                    x.Email == email);
        }

        public async Task<InsureeEntity?> GetByPhoneNumberAsync(
            string phoneNumber)
        {
            return await _context.Insurees
                .FirstOrDefaultAsync(x =>
                    x.PhoneNumber == phoneNumber);
        }

        public async Task<InsureeEntity?> GetByIdentityProofNumberAsync(
            string identityProofNumber)
        {
            return await _context.Insurees
                .FirstOrDefaultAsync(x =>
                    x.IdentityProofNumber ==
                    identityProofNumber);
        }

        public async Task<InsureeEntity?> GetByInsureeNumberAsync(
            string insureeNumber)
        {
            return await _context.Insurees
                .FirstOrDefaultAsync(x =>
                    x.InsureeNumber ==
                    insureeNumber);
        }

        public async Task UpdateAsync(InsureeEntity insuree)
        {
            _context.Insurees.Update(insuree);
            await _context.SaveChangesAsync();
        }

        public async Task<string?> GetLatestInsureeNumberAsync()
        {
            return await _context.Insurees
                .OrderByDescending(x => x.InsureeNumber)
                .Select(x => x.InsureeNumber)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<InsureeEntity>> GetAllInsureesAsync(CancellationToken cancellationToken)
        {
            return await _context.Insurees
                .Include(i => i.Policies)
                .ToListAsync(cancellationToken);
        }
    }
}