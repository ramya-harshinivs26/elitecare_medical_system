using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Mappings
{
    public class HospitalMappingProfile : Profile
    {
        public HospitalMappingProfile()
        {
            CreateMap<Hospital, HospitalResponseDTO>();

            // HospitalCode is NOT mapped from DTO — it is generated in HospitalService
            CreateMap<CreateHospitalDTO, Hospital>()
                .ForMember(dest => dest.HospitalCode, opt => opt.Ignore());

            CreateMap<UpdateHospitalDTO, Hospital>()
                .ForMember(dest => dest.HospitalCode, opt => opt.Ignore()); // never update the generated code

            CreateMap<HospitalUser, HospitalUserResponseDTO>()
                .ForMember(dest => dest.HospitalName, opt => opt.MapFrom(src => src.Hospital != null ? src.Hospital.HospitalName : string.Empty))
                .ForMember(dest => dest.HospitalCode, opt => opt.MapFrom(src => src.Hospital != null ? src.Hospital.HospitalCode : string.Empty));

            CreateMap<CreateHospitalUserDTO, HospitalUser>();
        }
    }
}
