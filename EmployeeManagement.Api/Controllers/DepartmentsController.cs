using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        [HttpGet] // GET: api/departments
        public ActionResult<IEnumerable<Department>> GetAll()
        {
            return Ok(DepartmentRepository.Departments);
        }

        [HttpGet("{id}")] // GET: api/departments/5
        public ActionResult<Department> GetById(int id)
        {
            var department = DepartmentRepository.Departments.FirstOrDefault(d => d.DepartmentId == id);
            if (department == null)
                return NotFound();

            return Ok(department);
        }

        [HttpPost] // POST: api/departments
        public ActionResult<Department> Create(Department department)
        {
            department.DepartmentId = DepartmentRepository.NextId++;
            DepartmentRepository.Departments.Add(department);

            return CreatedAtAction(nameof(GetById), new { id = department.DepartmentId }, department);
        }

        [HttpPut("{id}")] // PUT: api/departments/5
        public IActionResult Update(int id, Department department)
        {
            var existing = DepartmentRepository.Departments.FirstOrDefault(d => d.DepartmentId == id);
            if (existing == null)
                return NotFound();

            existing.DepartmentName = department.DepartmentName;
            existing.Location = department.Location;
            existing.Budget = department.Budget;

            // بما إن الاسم اتغير، لازم نحدّث نسخة الاسم "المسطّحة" المخزنة جوة كل موظف تابع للقسم ده
            foreach (var emp in EmployeeRepository.Employees.Where(e => e.DepartmentId == id))
            {
                emp.DepartmentName = existing.DepartmentName;
            }

            return NoContent(); // HTTP 204
        }

        [HttpDelete("{id}")] // DELETE: api/departments/5
        public IActionResult Delete(int id)
        {
            var department = DepartmentRepository.Departments.FirstOrDefault(d => d.DepartmentId == id);
            if (department == null)
                return NotFound();

            // Referential integrity: أي موظف كان تابع للقسم ده بيبقى "بدون قسم" بدل ما يفضل شاير ID قسم ملوش وجود
            foreach (var emp in EmployeeRepository.Employees.Where(e => e.DepartmentId == id))
            {
                emp.DepartmentId = null;
                emp.DepartmentName = null;
            }

            DepartmentRepository.Departments.Remove(department);
            return NoContent();
        }
    }
}
