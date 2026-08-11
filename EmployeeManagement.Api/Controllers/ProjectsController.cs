using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        [HttpGet] // GET: api/projects
        public ActionResult<IEnumerable<Project>> GetAll()
        {
            return Ok(ProjectRepository.Projects);
        }

        [HttpGet("{id}")] // GET: api/projects/5
        public ActionResult<Project> GetById(int id)
        {
            var project = ProjectRepository.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (project == null)
                return NotFound();

            return Ok(project);
        }

        [HttpPost] // POST: api/projects
        public ActionResult<Project> Create(Project project)
        {
            project.ProjectId = ProjectRepository.NextId++;
            ProjectRepository.Projects.Add(project);

            return CreatedAtAction(nameof(GetById), new { id = project.ProjectId }, project);
        }

        [HttpPut("{id}")] // PUT: api/projects/5
        public IActionResult Update(int id, Project project)
        {
            var existing = ProjectRepository.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (existing == null)
                return NotFound();

            existing.ProjectName = project.ProjectName;
            existing.StartDate = project.StartDate;
            existing.EndDate = project.EndDate;
            existing.Budget = project.Budget;

            // حدّث اسم المشروع "المسطّح" جوة أي assignment بيشاور عليه
            foreach (var assignment in EmployeeProjectRepository.Assignments.Where(a => a.ProjectId == id))
            {
                assignment.ProjectName = existing.ProjectName;
            }

            return NoContent();
        }

        [HttpDelete("{id}")] // DELETE: api/projects/5
        public IActionResult Delete(int id)
        {
            var project = ProjectRepository.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (project == null)
                return NotFound();

            // Referential integrity: امسح كل تعيينات الموظفين على المشروع ده الأول
            EmployeeProjectRepository.Assignments.RemoveAll(a => a.ProjectId == id);

            ProjectRepository.Projects.Remove(project);
            return NoContent();
        }
    }
}
