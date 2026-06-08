using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.DTO
{
    public class CreateClaimReviewDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;

        public string ReviewerUserId { get; set; } = string.Empty;
    }
}
