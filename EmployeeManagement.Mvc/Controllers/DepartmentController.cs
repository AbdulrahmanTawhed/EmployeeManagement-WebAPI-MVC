using EmployeeManagement.Mvc.Models;
using EmployeeManagement.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Mvc.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentApiService _departmentService;

        public DepartmentController(IDepartmentApiService departmentService)
        {
            _departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await _departmentService.GetAllAsync();
            return View(departments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);
            if (department == null) return NotFound();
            return View(department);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            var success = await _departmentService.CreateAsync(department);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to create department. Please try again.");
                return View(department);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);
            if (department == null) return NotFound();
            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            if (id != department.DepartmentId) return NotFound();

            if (!ModelState.IsValid)
                return View(department);

            var success = await _departmentService.UpdateAsync(id, department);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to update department. Please try again.");
                return View(department);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);
            if (department == null) return NotFound();
            return View(department);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // ملحوظة: مسح القسم بيسيب أي موظف كان تابع له بدون قسم (الـ API بتعمل ده تلقائيًا)
            await _departmentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
