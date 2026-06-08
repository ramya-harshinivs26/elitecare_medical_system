using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MedicalInsurance.Application.DTO; // Sharing DTOs

namespace MedicalInsurance.Blazor.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerDto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
            return result ?? new AuthResponseDTO { Success = false, Message = "Unknown error occurred" };
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
            return result ?? new AuthResponseDTO { Success = false, Message = "Unknown error occurred" };
        }

        public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDTO request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/forgot-password", request);
                return await response.Content.ReadFromJsonAsync<ApiResponse<string>>() ?? ApiResponse<string>.Failure("Invalid response");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Failure($"An error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDTO request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/reset-password", request);
                return await response.Content.ReadFromJsonAsync<ApiResponse<string>>() ?? ApiResponse<string>.Failure("Invalid response");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Failure($"An error occurred: {ex.Message}");
            }
        }
    }
}
