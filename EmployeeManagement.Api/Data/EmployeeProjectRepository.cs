using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Data
{
    // جدول ربط (Many-to-Many) بين Employee و Project
    // مفتاحه المركّب هو (EmployeeId, ProjectId) - يعني مفيش عمود Id مستقل زي باقي الجداول
    public static class EmployeeProjectRepository
    {
        public static List<EmployeeProject> Assignments = new List<EmployeeProject>
        {
            new EmployeeProject { EmployeeId = 1, ProjectId = 1, EmployeeName = "Ahmed Yousef", ProjectName = "Website Redesign" },
            new EmployeeProject { EmployeeId = 2, ProjectId = 1, EmployeeName = "Sara Hassan",  ProjectName = "Website Redesign" },
            new EmployeeProject { EmployeeId = 4, ProjectId = 2, EmployeeName = "Mohamed Ali",  ProjectName = "Payroll System" },
            new EmployeeProject { EmployeeId = 7, ProjectId = 3, EmployeeName = "Omar Khaled",  ProjectName = "Mobile App" }
        };
    }
}
