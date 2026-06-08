using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _hospitalRepository;
        private readonly IMapper _mapper;

        public HospitalService(IHospitalRepository hospitalRepository, IMapper mapper)
        {
            _hospitalRepository = hospitalRepository;
            _mapper = mapper;
        }

        public async Task<HospitalResponseDTO> CreateHospitalAsync(CreateHospitalDTO createHospitalDTO, CancellationToken cancellationToken)
        {
            // Validate Email uniqueness
            var existingEmail = await _hospitalRepository.GetByEmailAsync(createHospitalDTO.Email, cancellationToken);
            if (existingEmail != null)
                throw new Exception("A hospital with this email address is already registered.");

            // Validate RegistrationNumber uniqueness
            var existingRegNo = await _hospitalRepository.GetByRegistrationNumberAsync(createHospitalDTO.RegistrationNumber, cancellationToken);
            if (existingRegNo != null)
                throw new Exception("A hospital with this Registration Number is already registered.");

            // Auto-generate HospitalCode: HOSP-YYYY-XXXXXX (sequential, collision-safe)
            string hospitalCode = await GenerateUniqueHospitalCodeAsync(cancellationToken);

            var hospital = _mapper.Map<Hospital>(createHospitalDTO);
            hospital.HospitalCode = hospitalCode;
            hospital.CreatedDate = DateTime.UtcNow;
            hospital.IsActive = true;

            var createdHospital = await _hospitalRepository.AddAsync(hospital, cancellationToken);
            return _mapper.Map<HospitalResponseDTO>(createdHospital);
        }

        public async Task<IEnumerable<HospitalResponseDTO>> GetAllHospitalsAsync(CancellationToken cancellationToken)
        {
            var hospitals = await _hospitalRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<HospitalResponseDTO>>(hospitals);
        }

        public async Task<HospitalResponseDTO> GetHospitalByIdAsync(int id, CancellationToken cancellationToken)
        {
            var hospital = await _hospitalRepository.GetByIdAsync(id, cancellationToken);
            if (hospital == null) throw new Exception("Hospital not found.");

            return _mapper.Map<HospitalResponseDTO>(hospital);
        }

        public async Task<HospitalResponseDTO> UpdateHospitalAsync(UpdateHospitalDTO updateHospitalDTO, CancellationToken cancellationToken)
        {
            var hospital = await _hospitalRepository.GetByIdAsync(updateHospitalDTO.HospitalId, cancellationToken);
            if (hospital == null) throw new Exception("Hospital not found.");

            // Check if the new RegistrationNumber is taken by a DIFFERENT hospital
            var existingRegNo = await _hospitalRepository.GetByRegistrationNumberAsync(updateHospitalDTO.RegistrationNumber, cancellationToken);
            if (existingRegNo != null && existingRegNo.HospitalId != updateHospitalDTO.HospitalId)
                throw new Exception("Another hospital is already registered with this Registration Number.");

            _mapper.Map(updateHospitalDTO, hospital);
            hospital.UpdatedDate = DateTime.UtcNow;

            await _hospitalRepository.UpdateAsync(hospital, cancellationToken);

            return _mapper.Map<HospitalResponseDTO>(hospital);
        }

        /// <summary>
        /// Generates a unique hospital code in the format HOSP-YYYY-XXXXXX.
        /// Uses the current hospital count + 1 and verifies the code doesn't already exist.
        /// </summary>
        private async Task<string> GenerateUniqueHospitalCodeAsync(CancellationToken cancellationToken)
        {
            int count = await _hospitalRepository.GetCountAsync(cancellationToken);
            int sequence = count + 1;

            string candidate;
            do
            {
                candidate = $"HOSP-{DateTime.UtcNow.Year}-{sequence:D6}";
                var existing = await _hospitalRepository.GetByCodeAsync(candidate, cancellationToken);
                if (existing == null) break;
                sequence++;
            }
            while (true);

            return candidate;
        }
    }
}
