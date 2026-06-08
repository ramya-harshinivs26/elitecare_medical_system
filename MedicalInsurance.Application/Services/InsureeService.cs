using AutoMapper;
using FluentValidation;
using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Resources;
using MedicalInsurance.Domain.Entities;
using Microsoft.Extensions.Localization;    

namespace MedicalInsurance.Application.Services
{
    /// <summary>
    /// Service for managing Insuree operations such as creation and retrieval.
    /// </summary>
    public class InsureeService : IInsureeService
    {
        private readonly IInsureeRepository _repository;
        private readonly IInsureeNumberGenerator _numberGenerator;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IValidator<CreateInsureeDTO> _validator;

        /// <summary>
        /// Constructor for InsureeService, injecting necessary dependencies for repository access,
        /// number generation, mapping, localization, and validation.
        /// </summary>
        
        public InsureeService(
            IInsureeRepository repository,
            IInsureeNumberGenerator numberGenerator,
            IMapper mapper,
            IStringLocalizer<SharedResource> localizer,
             IValidator<CreateInsureeDTO> validator)

        {
            _repository = repository;
            _numberGenerator = numberGenerator;
            _mapper = mapper;
            _localizer = localizer;
            _validator = validator;

        }
        /// <summary>
        /// Insuree creation method that validates the input, 
        /// checks for duplicates, generates a unique insuree number,
        /// identifies the registration date, and saves the new insuree to the repository.
        /// </summary>

        public async Task<ApiResponse<IEnumerable<InsureeResponseDTO>>> GetAllInsureesAsync(CancellationToken cancellationToken)
        {
            var insurees = await _repository.GetAllInsureesAsync(cancellationToken);
            var result = _mapper.Map<IEnumerable<InsureeResponseDTO>>(insurees);
            return new ApiResponse<IEnumerable<InsureeResponseDTO>>(true, "Success", result);
        }

        public async Task<ApiResponse<InsureeResponseDTO>> CreateInsureeAsync(
            CreateInsureeDTO request,
            CancellationToken cancellationToken)
        {
            var validationResult =
               await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return ApiResponse<InsureeResponseDTO>.Failure(
                    string.Join(", ",
                        validationResult.Errors.Select(x => x.ErrorMessage)));
            } 

            var existingEmail =
                await _repository.GetByEmailAsync(request.Email);

            if (existingEmail != null)
            {
                return new ApiResponse<InsureeResponseDTO>(
                    false,
                    "Email already exists.",
                    null);
            }

            var existingPhone =
                await _repository.GetByPhoneNumberAsync(
                    request.PhoneNumber);

            if (existingPhone != null)
            {
                return new ApiResponse<InsureeResponseDTO>(
                    false,
                    "Phone number already exists.",
                    null);
            }

            var existingIdentity =
                await _repository.GetByIdentityProofNumberAsync(
                    request.IdentityProofNumber);

            if (existingIdentity != null)
            {
                return new ApiResponse<InsureeResponseDTO>(
                    false,
                    "Identity proof number already exists.",
                    null);
            }
            
           
            var insuree =
                _mapper.Map<InsureeEntity>(request);

            insuree.InsureeNumber =
                await _numberGenerator.GenerateAsync(
                    cancellationToken);

            insuree.RegistrationDate =
                DateTime.UtcNow;

            insuree.CreatedDate =
                DateTime.UtcNow;

            insuree.IsActive = true;

            await _repository.AddAsync(insuree);

            var response =
                _mapper.Map<InsureeResponseDTO>(insuree);

            return new ApiResponse<InsureeResponseDTO>(
                true,
                _localizer["InsureeCreatedSuccessfully"],
                response);
        }

        public async Task<ApiResponse<InsureeResponseDTO>>
            GetInsureeByNumberAsync(
                string insureeNumber,
                CancellationToken cancellationToken)
        {
            var insuree =
                await _repository.GetByInsureeNumberAsync(
                    insureeNumber);

            if (insuree == null)
            {
                return new ApiResponse<InsureeResponseDTO>(
                    false,
                    "Insuree not found.",
                    null);
            }

            var response =
                _mapper.Map<InsureeResponseDTO>(insuree);

            return new ApiResponse<InsureeResponseDTO>(
                true,
                "Insuree retrieved successfully.",
                response);
        }

        public async Task<ApiResponse<InsureeResponseDTO>> UpdateInsureeAsync(
            UpdateInsureeDTO request,
            CancellationToken cancellationToken)
        {
            var insuree = await _repository.GetByInsureeNumberAsync(request.InsureeNumber);
            if (insuree == null)
            {
                return new ApiResponse<InsureeResponseDTO>(
                    false,
                    "Insuree not found.",
                    null);
            }

            // Check email uniqueness if email changed
            if (!string.Equals(insuree.Email, request.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingEmail = await _repository.GetByEmailAsync(request.Email);
                if (existingEmail != null)
                    return new ApiResponse<InsureeResponseDTO>(false, "Email already exists.", null);
            }

            // Check phone uniqueness if phone changed
            if (!string.Equals(insuree.PhoneNumber, request.PhoneNumber, StringComparison.OrdinalIgnoreCase))
            {
                var existingPhone = await _repository.GetByPhoneNumberAsync(request.PhoneNumber);
                if (existingPhone != null)
                    return new ApiResponse<InsureeResponseDTO>(false, "Phone number already exists.", null);
            }

            // Update fields
            insuree.FirstName = request.FirstName;
            insuree.LastName = request.LastName;
            insuree.DateOfBirth = request.DateOfBirth;
            insuree.Gender = request.Gender;
            insuree.BloodGroup = request.BloodGroup;
            insuree.MaritalStatus = request.MaritalStatus;
            insuree.Email = request.Email;
            insuree.PhoneNumber = request.PhoneNumber;
            insuree.EmergencyContactName = request.EmergencyContactName;
            insuree.AlternatePhoneNumber = request.AlternatePhoneNumber;
            insuree.AddressLine1 = request.AddressLine1;
            insuree.AddressLine2 = request.AddressLine2;
            insuree.City = request.City;
            insuree.State = request.State;
            insuree.PostalCode = request.PostalCode;
            insuree.Country = request.Country;
            insuree.IdentityProofType = request.IdentityProofType;
            insuree.IdentityProofNumber = request.IdentityProofNumber;
            insuree.EmergencyContactRelationship = request.EmergencyContactRelationship;
            insuree.EmergencyContactPhone = request.EmergencyContactPhone;
            insuree.UpdatedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(insuree);

            var response = _mapper.Map<InsureeResponseDTO>(insuree);
            return new ApiResponse<InsureeResponseDTO>(true, "Profile updated successfully.", response);
        }
    }
}