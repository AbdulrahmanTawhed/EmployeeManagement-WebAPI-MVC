using EmployeeManagement.Mvc.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Mvc.Services
{
    public class EmployeeApiService : IEmployeeApiService
    {
        // الـ HttpClient بيتحقن (Dependency Injection) جوة الـ constructor
        private readonly HttpClient _httpClient;

        public EmployeeApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // الـ BaseAddress بتتحدد مركزيًا في Program.cs
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            var employees = await _httpClient.GetFromJsonAsync<List<Employee>>("api/employees");
            return employees ?? new List<Employee>();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/employees/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<Employee>();
        }

        public async Task<bool> CreateAsync(Employee employee)
        {
            var response = await _httpClient.PostAsJsonAsync("api/employees", employee);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Employee employee)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/employees/{id}", employee);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/employees/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
