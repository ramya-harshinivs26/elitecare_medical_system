using MedicalInsurance.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Application.DTOs.ClaimReview;
namespace MedicalInsurance.Application.Interfaces
{
    public interface IClaimReviewService
    {
        Task AssignClaimAsync(
            AssignClaimReviewDTO dto);

        Task StartReviewAsync(
            string claimNumber);

        Task RecommendApprovalAsync(
             ApproveClaimDTO dto);

        Task RecommendPartialApprovalAsync(
            PartialApproveClaimDTO dto);

        Task RecommendRejectionAsync(
            RejectClaimDTO dto);
    }
}
