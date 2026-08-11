using EmployeeManagement.Mvc.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Mvc.Services
{
    public class DepartmentApiService : IDepartmentApiService
    {
        private readonly HttpClient _httpClient;

        public DepartmentApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Department>> GetAllAsync()
        {
            var departments = await _httpClient.GetFromJsonAsync<List<Department>>("api/departments");
            return departments ?? new List<Department>();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/departments/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<Department>();
        }

        public async Task<bool> CreateAsync(Department department)
        {
            var response = await _httpClient.PostAsJsonAsync("api/departments", department);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Department department)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/departments/{id}", department);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/departments/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
