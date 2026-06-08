using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Services
{
    public class WaitingPeriodValidationService
        : IWaitingPeriodValidationService
    {
        public Task ValidateAsync(
            CustomerPolicyEntity policy)
        {
            if (DateTime.UtcNow <
                policy.WaitingPeriodEndDate)
            {
                throw new Exception(
                    "Waiting period not completed.");
            }

            return Task.CompletedTask;
        }

        public bool IsWaitingPeriodCompleted(
                DateTime waitingPeriodEndDate)
        {
            return DateTime.UtcNow >= waitingPeriodEndDate;
        }
    }
}
