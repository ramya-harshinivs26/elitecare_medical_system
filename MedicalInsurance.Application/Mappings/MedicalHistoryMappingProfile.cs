using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Mapping
{
    public class MedicalHistoryProfile : Profile
    {
        public MedicalHistoryProfile()
        {
            // Create DTO -> Entity
            CreateMap<CreateMedicalHistoryDTO, MedicalHistoryEntity>();


            // Entity -> Response DTO
            CreateMap<MedicalHistoryEntity, MedicalHistoryResponseDTO>()
               .ForMember(
                dest => dest.DiagnosisType,
                opt => opt.MapFrom(
                 src => src.DiagnosisType.ToString()))
               .ForMember(
                dest => dest.DiagnosedDate,
                opt => opt.MapFrom(
                 src => src.DiagnosisDate));
        }
    }
}