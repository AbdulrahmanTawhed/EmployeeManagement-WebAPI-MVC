using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Services
{
    public interface IProjectApiService
    {
        Task<List<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Project project);
        Task<bool> UpdateAsync(int id, Project project);
        Task<bool> DeleteAsync(int id);
    }
}
