using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Services
{
    // الـ Interface = "عقد" بيوصف العمليات اللي أي كلاس بيطبقه لازم يقدر يعملها
    public interface IEmployeeApiService
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Employee employee);
        Task<bool> UpdateAsync(int id, Employee employee);
        Task<bool> DeleteAsync(int id);
    }
}
