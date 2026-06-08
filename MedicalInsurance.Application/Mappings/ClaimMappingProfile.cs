using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Mappings;

public class ClaimMappingProfile : Profile
{
    public ClaimMappingProfile()
    {
        CreateMap<CreateClaimDTO, ClaimEntity>()
            .ForMember(dest => dest.HospitalRegistrationNumber, opt => opt.MapFrom(src => src.HospitalCode));

        CreateMap<ClaimEntity, ClaimResponseDTO>()
            .ForMember(dest => dest.ClaimDate, opt => opt.MapFrom(src => src.SubmissionDate ?? src.CreatedDate))
            .ForMember(dest => dest.HospitalCode, opt => opt.MapFrom(src => src.HospitalRegistrationNumber));

        CreateMap<ClaimDocument, ClaimDocumentResponseDTO>();

        CreateMap<UploadClaimDocumentDTO, ClaimDocument>();
    }
}