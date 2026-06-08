using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.ClaimReview
{
    /// <summary>
    /// Represents a request to assign a claim
    /// to a reviewer for review.
    /// </summary>
    public class AssignClaimReviewDTO
    {
        /// <summary>
        /// Claim number to be assigned.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string ClaimNumber { get; set; } = string.Empty;

        /// <summary>
        /// Reviewer user identifier.
        /// References the AspNetUsers table.
        /// </summary>
        [Required]
        [MaxLength(450)]
        public string ReviewerUserId { get; set; } = string.Empty;

        /// <summary>
        /// User who assigned the claim.
        /// Usually Claims Manager/Admin.
        /// </summary>
        [Required]
        [MaxLength(450)]
        public string AssignedByUserId { get; set; } = string.Empty;

        /// <summary>
        /// Optional assignment remarks.
        /// </summary>
        [MaxLength(1000)]
        public string? Remarks { get; set; }
    }
}
