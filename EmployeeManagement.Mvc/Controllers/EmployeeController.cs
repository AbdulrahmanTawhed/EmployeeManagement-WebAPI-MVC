using EmployeeManagement.Mvc.Models;
using EmployeeManagement.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.Mvc.Controllers
{
    public class EmployeeController : Controller
    {
        // مفيش DbContext هنا خالص - بس الـ Services اللي بتكلم الـ API
        private readonly IEmployeeApiService _employeeService;
        private readonly IDepartmentApiService _departmentService;

        public EmployeeController(IEmployeeApiService employeeService, IDepartmentApiService departmentService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllAsync();
            return View(employees);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        public async Task<IActionResult> Create()
        {
            var departments = await _departmentService.GetAllAsync();
            ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _departmentService.GetAllAsync();
                ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName");
                return View(employee);
            }

            var success = await _employeeService.CreateAsync(employee);
            if (!success)
                ModelState.AddModelError("", "Failed to create employee. Please try again.");
            else
                return RedirectToAction(nameof(Index));

            var deps = await _departmentService.GetAllAsync();
            ViewBag.Departments = new SelectList(deps, "DepartmentId", "DepartmentName");
            return View(employee);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();

            var departments = await _departmentService.GetAllAsync();
            ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();

            if (!ModelState.IsValid)
            {
                var departments = await _departmentService.GetAllAsync();
                ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
                return View(employee);
            }

            var success = await _employeeService.UpdateAsync(id, employee);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to update employee. Please try again.");
                var deps = await _departmentService.GetAllAsync();
                ViewBag.Departments = new SelectList(deps, "DepartmentId", "DepartmentName", employee.DepartmentId);
                return View(employee);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _employeeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
