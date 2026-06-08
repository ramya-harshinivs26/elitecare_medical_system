using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Domain.Entities;


namespace MedicalInsurance.Application.Interfaces
{
    public interface ICoverageValidationService
    {
        Task ValidateAsync(
            CustomerPolicyEntity policy,
            decimal claimAmount);
    }
}
