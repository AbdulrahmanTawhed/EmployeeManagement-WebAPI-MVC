using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Services
{
    public interface IDepartmentApiService
    {
        Task<List<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Department department);
        Task<bool> UpdateAsync(int id, Department department);
        Task<bool> DeleteAsync(int id);
    }
}
