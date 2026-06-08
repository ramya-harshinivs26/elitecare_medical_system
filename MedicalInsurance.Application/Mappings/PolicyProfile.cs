using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Mappings
{
    public class PolicyProfile : Profile
    {
        public PolicyProfile()
        {
            CreateMap<
                CreateCustomerPolicyDTO,
                CustomerPolicyEntity>();

            CreateMap<
                CustomerPolicyEntity,
                CustomerPolicyResponseDTO>()
                .ForMember(
                    dest => dest.PolicyStatus,
                    opt => opt.MapFrom(
                        src => src.PolicyStatus.ToString()))
                .ForMember(
                    dest => dest.CoPayPercentage,
                    opt => opt.MapFrom(
                        src => src.PolicyPlan != null ? src.PolicyPlan.CoPayPercentage : 0))
                .ForMember(
                    dest => dest.DeductibleAmount,
                    opt => opt.MapFrom(
                        src => src.PolicyPlan != null ? src.PolicyPlan.DeductibleAmount : 0));
        }
    }
}
