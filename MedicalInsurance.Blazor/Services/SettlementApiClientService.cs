using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs.Settlement;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MedicalInsurance.Blazor.Services;

public class SettlementApiClientService
{
    private readonly HttpClient _httpClient;

    public SettlementApiClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<SettlementResponseDTO>> ProcessSettlementAsync(ProcessSettlementDTO dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Settlement/process", dto);
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<ApiResponse<SettlementResponseDTO>>() 
                ?? new ApiResponse<SettlementResponseDTO> { Success = false, Message = "Failed to deserialize response" };
        }
        
        return new ApiResponse<SettlementResponseDTO> { Success = false, Message = "Failed to process settlement" };
    }

    public async Task<ApiResponse<SettlementResponseDTO>> GetSettlementAsync(string claimNumber)
    {
        var response = await _httpClient.GetAsync($"api/Settlement/{claimNumber}");
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<ApiResponse<SettlementResponseDTO>>() 
                ?? new ApiResponse<SettlementResponseDTO> { Success = false, Message = "Failed to deserialize response" };
        }
        
        return new ApiResponse<SettlementResponseDTO> { Success = false, Message = "Settlement not found" };
    }
}
