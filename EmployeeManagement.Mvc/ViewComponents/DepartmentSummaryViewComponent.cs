using EmployeeManagement.Mvc.Services;
using EmployeeManagement.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Mvc.ViewComponents
{
    [ViewComponent(Name = "DepartmentSummary")]
    public class DepartmentSummaryViewComponent : ViewComponent
    {
        private readonly IEmployeeApiService _employeeService;

        public DepartmentSummaryViewComponent(IEmployeeApiService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var employees = await _employeeService.GetAllAsync();

            var summaries = employees
                .GroupBy(e => e.DepartmentName)
                .Select(g => new DepartmentSummaryVm
                {
                    DepartmentName = g.Key ?? "Unknown",
                    EmployeeCount = g.Count(),
                    TotalSalary = g.Sum(e => e.EmployeeSalary ?? 0)
                })
                .ToList();

            return View(summaries);
        }
    }
}
