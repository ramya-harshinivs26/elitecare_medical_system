using MedicalInsurance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.DTO
{
    public class ClaimReviewResponseDto
    {
        public int ClaimReviewId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string ReviewerUserId { get; set; } = string.Empty;

        public ClaimReviewStatus ReviewStatus { get; set; }

        public decimal ApprovedAmount { get; set; }

        public string? Remarks { get; set; }
    }
}
