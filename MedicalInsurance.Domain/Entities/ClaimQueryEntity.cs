using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Entities
{
    public class ClaimQueryEntity : BaseEntity
    {
        public int ClaimQueryId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string QueryText { get; set; } = string.Empty;

        public string? ResponseText { get; set; }

        public DateTime QueryRaisedDate { get; set; }

        public DateTime? ResponseDate { get; set; }

        public string Status { get; set; } = string.Empty;

        // Navigation property
        public virtual ClaimEntity Claim { get; set; } = null!;
    }
}
