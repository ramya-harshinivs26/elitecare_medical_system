using MedicalInsurance.Application.DTO;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MedicalInsurance.Blazor.Services
{
    public class HospitalService
    {
        private readonly HttpClient _httpClient;

        public HospitalService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<HospitalResponseDTO>> GetAllHospitalsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<HospitalResponseDTO>>("api/Hospital") ?? new List<HospitalResponseDTO>();
        }

        public async Task<HospitalResponseDTO?> GetHospitalByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<HospitalResponseDTO>($"api/Hospital/{id}");
        }

        public async Task<HospitalResponseDTO?> CreateHospitalAsync(CreateHospitalDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Hospital", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<HospitalResponseDTO>();
            }
            return null; // Handle error appropriately in production
        }

        public async Task<List<HospitalUserResponseDTO>> GetUsersByHospitalIdAsync(int hospitalId)
        {
            return await _httpClient.GetFromJsonAsync<List<HospitalUserResponseDTO>>($"api/hospitals/{hospitalId}/users") ?? new List<HospitalUserResponseDTO>();
        }

        public async Task<HospitalUserResponseDTO?> CreateHospitalUserAsync(int hospitalId, CreateHospitalUserDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/hospitals/{hospitalId}/users", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<HospitalUserResponseDTO>();
            }
            return null; // Handle error appropriately
        }
    }
}
