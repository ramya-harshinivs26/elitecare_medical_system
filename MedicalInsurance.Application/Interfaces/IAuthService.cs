using MedicalInsurance.Application.DTO;
using System.Threading.Tasks;
using MedicalInsurance.Application.Common;

namespace MedicalInsurance.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto);
        Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
        Task<AuthResponseDTO> RefreshTokenForUserAsync(string email);
        Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDTO model);
        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDTO model);
    }
}
