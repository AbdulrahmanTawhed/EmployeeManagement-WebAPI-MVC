using EmployeeManagement.Mvc.Models;
using EmployeeManagement.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.Mvc.Controllers
{
    // بيدير جدول الربط (Many-to-Many) بين الموظفين والمشاريع
    public class EmployeeProjectController : Controller
    {
        private readonly IEmployeeProjectApiService _employeeProjectService;
        private readonly IEmployeeApiService _employeeService;
        private readonly IProjectApiService _projectService;

        public EmployeeProjectController(
            IEmployeeProjectApiService employeeProjectService,
            IEmployeeApiService employeeService,
            IProjectApiService projectService)
        {
            _employeeProjectService = employeeProjectService;
            _employeeService = employeeService;
            _projectService = projectService;
        }

        public async Task<IActionResult> Index()
        {
            var assignments = await _employeeProjectService.GetAllAsync();
            return View(assignments);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeProject assignment)
        {
            // بنشيل الـ Validation بتاعة الأسماء لأنها مش جايه من الفورم، هي بتتملى من الـ API نفسها
            ModelState.Remove(nameof(EmployeeProject.EmployeeName));
            ModelState.Remove(nameof(EmployeeProject.ProjectName));

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(assignment);
            }

            var success = await _employeeProjectService.CreateAsync(assignment);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to assign employee to project (maybe already assigned).");
                await LoadDropdownsAsync();
                return View(assignment);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int employeeId, int projectId)
        {
            var assignments = await _employeeProjectService.GetByEmployeeAsync(employeeId);
            var assignment = assignments.FirstOrDefault(a => a.ProjectId == projectId);
            if (assignment == null) return NotFound();
            return View(assignment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int employeeId, int projectId)
        {
            await _employeeProjectService.DeleteAsync(employeeId, projectId);
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdownsAsync()
        {
            var employees = await _employeeService.GetAllAsync();
            var projects = await _projectService.GetAllAsync();
            ViewBag.Employees = new SelectList(employees, "EmployeeId", "EmployeeName");
            ViewBag.Projects = new SelectList(projects, "ProjectId", "ProjectName");
        }
    }
}
