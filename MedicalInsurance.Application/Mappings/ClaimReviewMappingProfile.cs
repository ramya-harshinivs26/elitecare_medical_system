using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs;
using MedicalInsurance.Application.DTOs.ClaimReview;
using MedicalInsurance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {

        #region Claim Review

        CreateMap<ClaimReviewEntity,
           ClaimReviewResponseDto>();

        CreateMap<CreateClaimReviewDTO,
            ClaimReviewEntity>();

        CreateMap<AssignClaimReviewDTO,
            ClaimReviewEntity>();

        #endregion

        #region Claim Query

        CreateMap<ClaimQueryEntity,
            RaiseClaimQueryDTO>();

        CreateMap<ClaimQueryEntity,
            ClaimQueryDTO>();

        CreateMap<RaiseClaimQueryDTO,
            ClaimQueryEntity>();

        CreateMap<RespondClaimQueryDTO,
            ClaimQueryEntity>();

        CreateMap<StartClaimQueryDTO,
            ClaimQueryEntity>();

        #endregion

        #region Claim Status History

        CreateMap<ClaimStatusHistory,
            ClaimStatusHistoryDTO>();

        CreateMap<ClaimStatusHistoryDTO,
            ClaimStatusHistory>();

        #endregion

        #region Document Verification
        CreateMap<DocumentVerificationEntity,
                  DocumentVerificationDTO>();

        CreateMap<DocumentVerificationDTO,
                  DocumentVerificationEntity>();

        #endregion
    }
}
