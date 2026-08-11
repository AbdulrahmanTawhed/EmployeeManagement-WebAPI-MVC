using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Data
{
    public static class ProjectRepository
    {
        public static List<Project> Projects = new List<Project>
        {
            new Project { ProjectId = 1, ProjectName = "Website Redesign", StartDate = new DateOnly(2025, 1, 10), EndDate = new DateOnly(2025, 6, 30), Budget = 80000 },
            new Project { ProjectId = 2, ProjectName = "Payroll System", StartDate = new DateOnly(2025, 3, 1), EndDate = new DateOnly(2025, 12, 31), Budget = 150000 },
            new Project { ProjectId = 3, ProjectName = "Mobile App", StartDate = new DateOnly(2026, 1, 15), EndDate = null, Budget = 220000 }
        };

        public static int NextId = Projects.Max(p => p.ProjectId) + 1;
    }
}
