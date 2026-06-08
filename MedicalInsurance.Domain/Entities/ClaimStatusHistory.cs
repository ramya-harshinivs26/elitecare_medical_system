using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Domain.Entities
{ 
    /// <summary>
    /// Represents the claim status and stores the history 
    /// </summary>
    public class ClaimStatusHistory : BaseEntity
    {
        public int ClaimStatusHistoryId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string OldStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public string ChangedBy { get; set; } = string.Empty;

        public DateTime ChangedDate { get; set; }

        public string? Remarks { get; set; }

        // Navigation property
        public virtual ClaimEntity Claim { get; set; } = null!;
    }
}
