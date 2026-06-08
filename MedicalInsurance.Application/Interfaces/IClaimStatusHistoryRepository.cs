using MedicalInsurance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IClaimStatusHistoryRepository
    {
        Task AddAsync(ClaimStatusHistory history);

        Task<IEnumerable<ClaimStatusHistory>>
            GetByClaimNumberAsync(string claimNumber);

        Task<int> SaveChangesAsync();
    }
}
