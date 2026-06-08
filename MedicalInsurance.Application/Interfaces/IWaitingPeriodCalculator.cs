using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IWaitingPeriodCalculator
    {
        DateTime Calculate(
            DateTime policyStartDate,
            int waitingPeriodMonths);
    }
}