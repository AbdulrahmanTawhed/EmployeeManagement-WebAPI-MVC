using EmployeeManagement.Mvc.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Mvc.Services
{
    public class EmployeeProjectApiService : IEmployeeProjectApiService
    {
        private readonly HttpClient _httpClient;

        public EmployeeProjectApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<EmployeeProject>> GetAllAsync()
        {
            var assignments = await _httpClient.GetFromJsonAsync<List<EmployeeProject>>("api/employeeprojects");
            return assignments ?? new List<EmployeeProject>();
        }

        public async Task<List<EmployeeProject>> GetByEmployeeAsync(int employeeId)
        {
            var assignments = await _httpClient.GetFromJsonAsync<List<EmployeeProject>>($"api/employeeprojects/employee/{employeeId}");
            return assignments ?? new List<EmployeeProject>();
        }

        public async Task<List<EmployeeProject>> GetByProjectAsync(int projectId)
        {
            var assignments = await _httpClient.GetFromJsonAsync<List<EmployeeProject>>($"api/employeeprojects/project/{projectId}");
            return assignments ?? new List<EmployeeProject>();
        }

        public async Task<bool> CreateAsync(EmployeeProject assignment)
        {
            var response = await _httpClient.PostAsJsonAsync("api/employeeprojects", assignment);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int employeeId, int projectId)
        {
            var response = await _httpClient.DeleteAsync($"api/employeeprojects/{employeeId}/{projectId}");
            return response.IsSuccessStatusCode;
        }
    }
}
