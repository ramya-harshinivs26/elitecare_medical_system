using AutoMapper;
using FluentValidation;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Services;

public class MedicalHistoryService
: IMedicalHistoryService
{
    private readonly IMedicalHistoryRepository _repository;
    private readonly IInsureeRepository _insureeRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateMedicalHistoryDTO> _validator;


public MedicalHistoryService(
    IMedicalHistoryRepository repository,
    IInsureeRepository insureeRepository,
    IMapper mapper,
    IValidator<CreateMedicalHistoryDTO> validator)
    {
        _repository = repository;
        _insureeRepository = insureeRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<ApiResponse<MedicalHistoryResponseDTO>>
        CreateMedicalHistoryAsync(
            CreateMedicalHistoryDTO request,
            CancellationToken cancellationToken)
    {
        var validationResult =
            await _validator.ValidateAsync(
                request,
                cancellationToken);

        if (!validationResult.IsValid)
        {
            return ApiResponse<MedicalHistoryResponseDTO>
                .Failure(
                    string.Join(", ",
                    validationResult.Errors
                        .Select(x => x.ErrorMessage)));
        }

        var insuree =
            await _insureeRepository
                .GetByInsureeNumberAsync(
                    request.InsureeNumber);

        if (insuree == null)
        {
            return ApiResponse<MedicalHistoryResponseDTO>
                .Failure("Insuree not found.");
        }

        var entity =
            _mapper.Map<MedicalHistoryEntity>(request);

        entity.CreatedDate = DateTime.UtcNow;
        entity.IsActive = true;

        await _repository.AddAsync(entity);

        var response =
            _mapper.Map<MedicalHistoryResponseDTO>(entity);

        return new ApiResponse<MedicalHistoryResponseDTO>(
            true,
            "Medical history created successfully.",
            response);
    }

    public async Task<ApiResponse<List<MedicalHistoryResponseDTO>>>
        GetMedicalHistoryByInsureeAsync(
            string insureeNumber,
            CancellationToken cancellationToken)
    {
        var insuree =
            await _insureeRepository
                .GetByInsureeNumberAsync(
                    insureeNumber);

        if (insuree == null)
        {
            return new ApiResponse<List<MedicalHistoryResponseDTO>>(
                false,
                "Insuree not found.",
                null);
        }

        var records =
            await _repository
                .GetByInsureeNumberAsync(
                    insureeNumber);

        var response =
            _mapper.Map<List<MedicalHistoryResponseDTO>>(
                records);

        return new ApiResponse<List<MedicalHistoryResponseDTO>>(
            true,
            "Medical history retrieved successfully.",
            response);
    }

    public async Task<ApiResponse<MedicalHistoryResponseDTO>>
        GetMedicalHistoryByIdAsync(
            int medicalHistoryId,
            CancellationToken cancellationToken)
    {
        var record =
            await _repository
                .GetByIdAsync(
                    medicalHistoryId);

        if (record == null)
        {
            return new ApiResponse<MedicalHistoryResponseDTO>(
                false,
                "Medical history not found.",
                null);
        }

        var response =
            _mapper.Map<MedicalHistoryResponseDTO>(
                record);

        return new ApiResponse<MedicalHistoryResponseDTO>(
            true,
            "Medical history retrieved successfully.",
            response);
    }

}
