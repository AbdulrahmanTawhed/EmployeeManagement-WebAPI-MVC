using EmployeeManagement.Mvc.Models;
using EmployeeManagement.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Mvc.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectApiService _projectService;

        public ProjectController(IProjectApiService projectService)
        {
            _projectService = projectService;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _projectService.GetAllAsync();
            return View(projects);
        }

        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (!ModelState.IsValid)
                return View(project);

            var success = await _projectService.CreateAsync(project);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to create project. Please try again.");
                return View(project);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.ProjectId) return NotFound();

            if (!ModelState.IsValid)
                return View(project);

            var success = await _projectService.UpdateAsync(id, project);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to update project. Please try again.");
                return View(project);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // ملحوظة: مسح المشروع بيمسح كل تعيينات الموظفين عليه (الـ API بتعمل ده تلقائيًا)
            await _projectService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
