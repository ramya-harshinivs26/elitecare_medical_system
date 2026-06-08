using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MedicalInsurance.Application.Interfaces.Repositories
{
    public interface IClaimNumberGenerator
    {
        Task<string> GenerateAsync(
            CancellationToken cancellationToken);
    }
}