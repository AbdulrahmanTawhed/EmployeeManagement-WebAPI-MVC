using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Data
{
    // static List = بتفضل موجودة في ذاكرة السيرفر طول ما هو شغال (مفيش داتا بيز حقيقية)
    public static class DepartmentRepository
    {
        public static List<Department> Departments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT", Location = "Cairo - Building A", Budget = 500000 },
            new Department { DepartmentId = 2, DepartmentName = "HR", Location = "Cairo - Building B", Budget = 200000 },
            new Department { DepartmentId = 3, DepartmentName = "Finance", Location = "Mansoura - Building C", Budget = 350000 }
        };

        public static int NextId = Departments.Max(d => d.DepartmentId) + 1;
    }
}
