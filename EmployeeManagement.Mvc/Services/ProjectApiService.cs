using EmployeeManagement.Mvc.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Mvc.Services
{
    public class ProjectApiService : IProjectApiService
    {
        private readonly HttpClient _httpClient;

        public ProjectApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Project>> GetAllAsync()
        {
            var projects = await _httpClient.GetFromJsonAsync<List<Project>>("api/projects");
            return projects ?? new List<Project>();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/projects/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<Project>();
        }

        public async Task<bool> CreateAsync(Project project)
        {
            var response = await _httpClient.PostAsJsonAsync("api/projects", project);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Project project)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/projects/{id}", project);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/projects/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
