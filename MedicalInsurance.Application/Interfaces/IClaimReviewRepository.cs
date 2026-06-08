using MedicalInsurance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IClaimReviewRepository
    {
        Task<ClaimReviewEntity?> GetByIdAsync(int id);

        Task<ClaimReviewEntity?> GetByClaimNumberAsync(string claimNumber);

        Task AddAsync(ClaimReviewEntity review);

        Task UpdateAsync(ClaimReviewEntity review);

        Task<int> SaveChangesAsync();
    }
}
