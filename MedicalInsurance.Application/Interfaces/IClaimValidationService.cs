using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Application.DTO;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IClaimValidationService
    {
        Task ValidateClaimCreationAsync(
            CreateClaimDTO request,
            CancellationToken cancellationToken);
    }
}
