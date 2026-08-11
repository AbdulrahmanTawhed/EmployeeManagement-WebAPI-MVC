using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Services
{
    public interface IEmployeeProjectApiService
    {
        Task<List<EmployeeProject>> GetAllAsync();
        Task<List<EmployeeProject>> GetByEmployeeAsync(int employeeId);
        Task<List<EmployeeProject>> GetByProjectAsync(int projectId);
        Task<bool> CreateAsync(EmployeeProject assignment);
        Task<bool> DeleteAsync(int employeeId, int projectId);
    }
}
