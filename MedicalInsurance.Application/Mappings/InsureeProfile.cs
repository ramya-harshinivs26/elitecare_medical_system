using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Mappings
{
    public class InsureeProfile : Profile
    {
        public InsureeProfile()
        {
            CreateMap<CreateInsureeDTO, InsureeEntity>();

            CreateMap<InsureeEntity, InsureeResponseDTO>()
                .ForMember(dest => dest.PolicyNumbers, opt => opt.MapFrom(src => src.Policies.Select(p => p.PolicyNumber).ToList()));
        }
    }
}