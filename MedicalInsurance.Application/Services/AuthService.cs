using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Application.Common;

namespace MedicalInsurance.Application.Services
{ 
    /// <summary>
    /// Handles user authentication operations such as 
    /// registeration, login and JWT token generation.
    /// </summary>
    public class AuthService : IAuthService
    {
        /// <summary>
        /// ASP.NET Identity user manager used for
        /// user creation, validation, and role management.
        /// </summary>
        private readonly UserManager<ApplicationUser> _userManager;
        /// <summary>
        /// Provides access to JWT configuration settings. 
        /// </summary>
        private readonly IConfiguration _configuration;
        /// <summary>
        /// Repository for insuree operations
        /// </summary>
        private readonly IInsureeRepository _insureeRepository;
        /// <summary>
        /// Service responsible for insuree number generation.
        /// </summary>
        private readonly IInsureeNumberGenerator _insureeNumberGenerator;
         
        /// <summary>
        /// /Initializes a new instance of the AuthService
        /// </summary>
        /// <param name="userManager">ASP.Net Identity user manager.</param>
        /// <param name="configuration">Application configuration.</param>
        /// <param name="insureeRepository">Repository of insuree data access.</param>
        /// <param name="insureeNumberGenerator">service to generate insuree numbers.</param>
        public AuthService(
            UserManager<ApplicationUser> userManager, 
            IConfiguration configuration,
            IInsureeRepository insureeRepository,
            IInsureeNumberGenerator insureeNumberGenerator)
        {
            _userManager = userManager;
            _configuration = configuration;
            _insureeRepository = insureeRepository;
            _insureeNumberGenerator = insureeNumberGenerator;
        }

        /// <summary>
        /// Registers a new insuree account.
        /// </summary>
        /// <param name="dto">Registration details.</param>
        /// <returns>Authentication response indicating success or failure.</returns>
        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
        {
            var userExists = await _userManager.FindByEmailAsync(dto.Email);
            if (userExists != null)
                return new AuthResponseDTO { Success = false, Message = "User already exists!" };

            if (dto.Role != "Insuree")
            {
                return new AuthResponseDTO { Success = false, Message = "Only Insurees can self-register." };
            }
            //Receives the user input details
            ApplicationUser user = new()
            {
                Email = dto.Email,
                UserName = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                RoleType = dto.Role,
                InsureeNumber = null
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                return new AuthResponseDTO { Success = false, Message = $"User creation failed! {errors}" };
            }

            await _userManager.AddToRoleAsync(user, "Insuree");

            return new AuthResponseDTO { Success = true, Message = "User created successfully!" };
        }

        /// <summary>
        /// Authenticates a user and generates the JWT token.
        /// </summary>
        /// <param name="dto">Login credentials</param>
        /// <returns>Authentication response containing JWT token.</returns>
        public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
        { 
            //Finds the user and verifies the password.
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user != null && await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                var userRoles = await _userManager.GetRolesAsync(user);

                var authClaims = new List<Claim>
                {
                    new Claim("unique_name", user.UserName ?? string.Empty),
                    new Claim("given_name", $"{user.FirstName} {user.LastName}"),
                    new Claim("role", user.RoleType), // We use RoleType property for simplicity
                    new Claim("UserId", user.Id),
                };

                if (!string.IsNullOrEmpty(user.InsureeNumber))
                {
                    authClaims.Add(new Claim("InsureeNumber", user.InsureeNumber));
                }

                if (!string.IsNullOrEmpty(user.HospitalCode))
                {
                    authClaims.Add(new Claim("HospitalCode", user.HospitalCode));
                }

                var token = GetToken(authClaims);

                return new AuthResponseDTO
                {
                    Success = true,
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    UserRole = user.RoleType,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    InsureeNumber = user.InsureeNumber
                };
            }
            return new AuthResponseDTO { Success = false, Message = "Invalid login credentials." };
        }
        public async Task<AuthResponseDTO> RefreshTokenForUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var authClaims = new List<Claim>
                {
                    new Claim("unique_name", user.UserName ?? string.Empty),
                    new Claim("given_name", $"{user.FirstName} {user.LastName}"),
                    new Claim("role", user.RoleType),
                    new Claim("UserId", user.Id),
                };

                if (!string.IsNullOrEmpty(user.InsureeNumber))
                {
                    authClaims.Add(new Claim("InsureeNumber", user.InsureeNumber));
                }

                if (!string.IsNullOrEmpty(user.HospitalCode))
                {
                    authClaims.Add(new Claim("HospitalCode", user.HospitalCode));
                }

                var token = GetToken(authClaims);

                return new AuthResponseDTO
                {
                    Success = true,
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    UserRole = user.RoleType,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    InsureeNumber = user.InsureeNumber,
                    HospitalCode = user.HospitalCode
                };
            }
            return new AuthResponseDTO { Success = false, Message = "User not found." };
        }

        public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // To prevent email enumeration, return a generic success message even if user not found.
                // However, for development, we will return an error so we know it failed.
                return ApiResponse<string>.Failure("User not found.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            
            // In a real application, you would send this token via email.
            // For this project, we will return the token directly in the response data for easy testing.
            return ApiResponse<string>.SuccessResponse(token, "Password reset token generated.");
        }

        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return ApiResponse<string>.Failure("Invalid request.");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                return ApiResponse<string>.SuccessResponse("null", "Password has been reset successfully.");
            }

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return ApiResponse<string>.Failure($"Failed to reset password: {errors}");
        }

        /// <summary>
        /// Generates a signed JWT Token containing user claims.
        /// </summary>
        /// <param name="authClaims">Claims to include it in token.</param>
        /// <returns>JWT security token.</returns>
        private JwtSecurityToken GetToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"] ?? "super_secret_key_12345678901234567890"));

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

            return token;
        }
    }
}
