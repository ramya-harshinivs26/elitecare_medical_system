using MedicalInsurance.Application.DTO;

using System.Net.Http.Json;

namespace MedicalInsurance.Blazor.Services
{
    public class PolicyManagementApiClientService
    {
        private readonly HttpClient _httpClient;

        public PolicyManagementApiClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<IEnumerable<PolicyPlanDTO>>?> GetLatestPolicyPlansAsync(bool onlyActive = true)
        {
            return await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<PolicyPlanDTO>>>($"api/PolicyPlan?onlyActive={onlyActive}");
        }

        public async Task<ApiResponse<PolicyPlanDTO>?> GetPolicyPlanByIdAsync(string id)
        {
            return await _httpClient.GetFromJsonAsync<ApiResponse<PolicyPlanDTO>>($"api/PolicyPlan/{id}");
        }

        public async Task<ApiResponse<PolicyPlanDTO>?> CreatePlanAsync(CreatePolicyPlanDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/PolicyPlan", dto);
            return await response.Content.ReadFromJsonAsync<ApiResponse<PolicyPlanDTO>>();
        }

        public async Task<ApiResponse<PolicyPlanDTO>?> UpdatePlanAsync(UpdatePolicyPlanDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync("api/PolicyPlan", dto);
            return await response.Content.ReadFromJsonAsync<ApiResponse<PolicyPlanDTO>>();
        }

        public async Task<ApiResponse<bool>> TogglePlanStatusAsync(string id)
        {
            var response = await _httpClient.PatchAsync($"api/PolicyPlan/{id}/toggle-status", null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }

        public async Task<ApiResponse<IEnumerable<PolicyCategoryDTO>>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/PolicyPlan/categories");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<PolicyCategoryDTO>>>();
        }

        public async Task<ApiResponse<PolicyCategoryDTO>> CreateCategoryAsync(CreatePolicyCategoryDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/PolicyPlan/categories", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<PolicyCategoryDTO>>();
        }

        public async Task<ApiResponse<IEnumerable<PolicySubCategoryDTO>>> GetSubCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/PolicyPlan/subcategories");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<PolicySubCategoryDTO>>>();
        }

        public async Task<ApiResponse<PolicySubCategoryDTO>> CreateSubCategoryAsync(CreatePolicySubCategoryDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/PolicyPlan/subcategories", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<PolicySubCategoryDTO>>();
        }
    }
}
