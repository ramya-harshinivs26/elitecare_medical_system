using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Application.Interfaces;

namespace MedicalInsurance.Application.Services
{
    public class WaitingPeriodCalculator
        : IWaitingPeriodCalculator
    {
        public DateTime Calculate(
            DateTime policyStartDate,
            int waitingPeriodMonths)
        {
            return policyStartDate
                .AddMonths(waitingPeriodMonths);
        }
    }
}
