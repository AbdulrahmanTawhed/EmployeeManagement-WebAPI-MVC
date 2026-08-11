using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Data
{
    public static class EmployeeRepository
    {
        // 9 موظفين مبدئيًا (أكتر من 2 زي المطلوب) - من غير أي Database
        public static List<Employee> Employees = new List<Employee>
        {
            new Employee { EmployeeId = 1, EmployeeName = "Ahmed Yousef", EmployeeAge = 25, EmployeeSalary = 5000, HireDate = new DateOnly(2022, 1, 15), Email = "ahmed.yousef@company.com", DepartmentId = 1, DepartmentName = "IT" },
            new Employee { EmployeeId = 2, EmployeeName = "Sara Hassan", EmployeeAge = 22, EmployeeSalary = 4000, HireDate = new DateOnly(2023, 8, 10), Email = "sara.hassan@company.com", DepartmentId = 1, DepartmentName = "IT" },
            new Employee { EmployeeId = 3, EmployeeName = "Youssef Adel", EmployeeAge = 27, EmployeeSalary = 5500, HireDate = new DateOnly(2021, 11, 1), Email = "youssef.adel@company.com", DepartmentId = 1, DepartmentName = "IT" },
            new Employee { EmployeeId = 4, EmployeeName = "Mohamed Ali", EmployeeAge = 30, EmployeeSalary = 7500, HireDate = new DateOnly(2020, 5, 20), Email = "mohamed.ali@company.com", DepartmentId = 2, DepartmentName = "HR" },
            new Employee { EmployeeId = 5, EmployeeName = "Mona Tarek", EmployeeAge = 26, EmployeeSalary = 4800, HireDate = new DateOnly(2022, 6, 12), Email = "mona.tarek@company.com", DepartmentId = 2, DepartmentName = "HR" },
            new Employee { EmployeeId = 6, EmployeeName = "Karim Nabil", EmployeeAge = 24, EmployeeSalary = 4200, HireDate = new DateOnly(2023, 2, 1), Email = "karim.nabil@company.com", DepartmentId = 2, DepartmentName = "HR" },
            new Employee { EmployeeId = 7, EmployeeName = "Omar Khaled", EmployeeAge = 28, EmployeeSalary = 6200, HireDate = new DateOnly(2021, 3, 5), Email = "omar.khaled@company.com", DepartmentId = 3, DepartmentName = "Finance" },
            new Employee { EmployeeId = 8, EmployeeName = "Nourhan Fathy", EmployeeAge = 29, EmployeeSalary = 6800, HireDate = new DateOnly(2020, 9, 18), Email = "nourhan.fathy@company.com", DepartmentId = 3, DepartmentName = "Finance" },
            new Employee { EmployeeId = 9, EmployeeName = "Hana Adel", EmployeeAge = 23, EmployeeSalary = 4500, HireDate = new DateOnly(2023, 4, 22), Email = "hana.adel@company.com", DepartmentId = 3, DepartmentName = "Finance" }
        };

        public static int NextId = Employees.Max(e => e.EmployeeId) + 1;
    }
}
