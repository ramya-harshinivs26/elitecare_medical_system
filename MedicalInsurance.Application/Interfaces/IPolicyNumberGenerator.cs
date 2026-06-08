using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IPolicyNumberGenerator
    {
        Task<string> GenerateAsync(
            string policyPlanId,
            CancellationToken cancellationToken);
    }
}