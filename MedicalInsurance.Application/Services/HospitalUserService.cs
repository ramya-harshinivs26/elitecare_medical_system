using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Services
{
    public class HospitalUserService : IHospitalUserService
    {
        private readonly IHospitalUserRepository _hospitalUserRepository;
        private readonly IHospitalRepository _hospitalRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public HospitalUserService(
            IHospitalUserRepository hospitalUserRepository,
            IHospitalRepository hospitalRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _hospitalUserRepository = hospitalUserRepository;
            _hospitalRepository = hospitalRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<HospitalUserResponseDTO> CreateHospitalUserAsync(CreateHospitalUserDTO createHospitalUserDTO, CancellationToken cancellationToken)
        {
            // 1. Verify the hospital exists and get its code
            var hospital = await _hospitalRepository.GetByIdAsync(createHospitalUserDTO.HospitalId, cancellationToken);
            if (hospital == null)
                throw new Exception($"Hospital with ID {createHospitalUserDTO.HospitalId} was not found.");

            // 2. Create Identity User with the Hospital role and HospitalCode claim
            var applicationUser = new ApplicationUser
            {
                UserName = createHospitalUserDTO.Email,
                Email = createHospitalUserDTO.Email,
                FirstName = createHospitalUserDTO.FirstName,
                LastName = createHospitalUserDTO.LastName,
                RoleType = "Hospital",
                HospitalCode = hospital.HospitalCode  // stored so it flows into JWT
            };

            var result = await _userManager.CreateAsync(applicationUser, createHospitalUserDTO.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(" ", System.Linq.Enumerable.Select(result.Errors, e => e.Description));
                throw new Exception($"Failed to create user account: {errors}");
            }

            // 3. Assign "Hospital" role so role-based authorization works
            await _userManager.AddToRoleAsync(applicationUser, "Hospital");

            // 4. Create HospitalUser domain entity
            var hospitalUser = _mapper.Map<HospitalUser>(createHospitalUserDTO);
            hospitalUser.UserId = applicationUser.Id;
            hospitalUser.CreatedDate = DateTime.UtcNow;
            hospitalUser.IsActive = true;

            var createdHospitalUser = await _hospitalUserRepository.AddAsync(hospitalUser, cancellationToken);

            var response = _mapper.Map<HospitalUserResponseDTO>(createdHospitalUser);
            response.HospitalCode = hospital.HospitalCode;
            return response;
        }

        public async Task<IEnumerable<HospitalUserResponseDTO>> GetAllHospitalUsersAsync(CancellationToken cancellationToken)
        {
            var users = await _hospitalUserRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<HospitalUserResponseDTO>>(users);
        }

        public async Task<HospitalUserResponseDTO> GetHospitalUserByIdAsync(int id, CancellationToken cancellationToken)
        {
            var user = await _hospitalUserRepository.GetByIdAsync(id, cancellationToken);
            if (user == null) throw new Exception("Hospital User not found.");

            return _mapper.Map<HospitalUserResponseDTO>(user);
        }

        public async Task<IEnumerable<HospitalUserResponseDTO>> GetUsersByHospitalIdAsync(int hospitalId, CancellationToken cancellationToken)
        {
            var users = await _hospitalUserRepository.GetByHospitalIdAsync(hospitalId, cancellationToken);
            return _mapper.Map<IEnumerable<HospitalUserResponseDTO>>(users);
        }
    }
}
