using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IInsureeRepository
    {
        Task AddAsync(InsureeEntity insuree);

        Task<InsureeEntity?> GetByEmailAsync(
            string email);

        Task<InsureeEntity?> GetByPhoneNumberAsync(
            string phoneNumber);

        Task<InsureeEntity?> GetByIdentityProofNumberAsync(
            string identityProofNumber);

        Task<InsureeEntity?> GetByInsureeNumberAsync(
            string insureeNumber);

        Task UpdateAsync(InsureeEntity insuree);

        Task<string?> GetLatestInsureeNumberAsync();

        Task<IEnumerable<InsureeEntity>> GetAllInsureesAsync(CancellationToken cancellationToken);
    }
}