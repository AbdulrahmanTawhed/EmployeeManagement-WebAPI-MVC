using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeProjectsController : ControllerBase
    {
        [HttpGet] // GET: api/employeeprojects  -> كل التعيينات
        public ActionResult<IEnumerable<EmployeeProject>> GetAll()
        {
            return Ok(EmployeeProjectRepository.Assignments);
        }

        [HttpGet("employee/{employeeId}")] // GET: api/employeeprojects/employee/3 -> مشاريع موظف معين
        public ActionResult<IEnumerable<EmployeeProject>> GetByEmployee(int employeeId)
        {
            var result = EmployeeProjectRepository.Assignments.Where(a => a.EmployeeId == employeeId);
            return Ok(result);
        }

        [HttpGet("project/{projectId}")] // GET: api/employeeprojects/project/2 -> موظفين مشروع معين
        public ActionResult<IEnumerable<EmployeeProject>> GetByProject(int projectId)
        {
            var result = EmployeeProjectRepository.Assignments.Where(a => a.ProjectId == projectId);
            return Ok(result);
        }

        [HttpPost] // POST: api/employeeprojects  -> تعيين موظف على مشروع
        public ActionResult<EmployeeProject> Create(EmployeeProject assignment)
        {
            var employee = EmployeeRepository.Employees.FirstOrDefault(e => e.EmployeeId == assignment.EmployeeId);
            if (employee == null)
                return BadRequest("Employee not found.");

            var project = ProjectRepository.Projects.FirstOrDefault(p => p.ProjectId == assignment.ProjectId);
            if (project == null)
                return BadRequest("Project not found.");

            // منع تكرار نفس التعيين (نفس الموظف على نفس المشروع مرتين)
            var alreadyExists = EmployeeProjectRepository.Assignments
                .Any(a => a.EmployeeId == assignment.EmployeeId && a.ProjectId == assignment.ProjectId);
            if (alreadyExists)
                return Conflict("This employee is already assigned to this project.");

            assignment.EmployeeName = employee.EmployeeName;
            assignment.ProjectName = project.ProjectName;

            EmployeeProjectRepository.Assignments.Add(assignment);

            return CreatedAtAction(nameof(GetByEmployee), new { employeeId = assignment.EmployeeId }, assignment);
        }

        [HttpDelete("{employeeId}/{projectId}")] // DELETE: api/employeeprojects/3/1 -> إلغاء التعيين
        public IActionResult Delete(int employeeId, int projectId)
        {
            var assignment = EmployeeProjectRepository.Assignments
                .FirstOrDefault(a => a.EmployeeId == employeeId && a.ProjectId == projectId);

            if (assignment == null)
                return NotFound();

            EmployeeProjectRepository.Assignments.Remove(assignment);
            return NoContent();
        }
    }
}
