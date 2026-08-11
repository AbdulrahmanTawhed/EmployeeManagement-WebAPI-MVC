using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [ApiController]                 // بتفعّل تلقائيًا: Validation + رجوع 400 لو الداتا غلط
    [Route("api/[controller]")]     // شكل الرابط: api/employees
    public class EmployeesController : ControllerBase
    {
        [HttpGet] // GET: api/employees
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            return Ok(EmployeeRepository.Employees);
        }

        [HttpGet("{id}")] // GET: api/employees/5
        public ActionResult<Employee> GetById(int id)
        {
            var employee = EmployeeRepository.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPost] // POST: api/employees
        public ActionResult<Employee> Create(Employee employee)
        {
            var dept = DepartmentRepository.Departments.FirstOrDefault(d => d.DepartmentId == employee.DepartmentId);
            employee.DepartmentName = dept?.DepartmentName;

            employee.EmployeeId = EmployeeRepository.NextId++;
            EmployeeRepository.Employees.Add(employee);

            return CreatedAtAction(nameof(GetById), new { id = employee.EmployeeId }, employee);
        }

        [HttpPut("{id}")] // PUT: api/employees/5
        public IActionResult Update(int id, Employee employee)
        {
            var existing = EmployeeRepository.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if (existing == null)
                return NotFound();

            var dept = DepartmentRepository.Departments.FirstOrDefault(d => d.DepartmentId == employee.DepartmentId);

            existing.EmployeeName = employee.EmployeeName;
            existing.EmployeeAge = employee.EmployeeAge;
            existing.EmployeeSalary = employee.EmployeeSalary;
            existing.HireDate = employee.HireDate;
            existing.Email = employee.Email;
            existing.DepartmentId = employee.DepartmentId;
            existing.DepartmentName = dept?.DepartmentName;

            return NoContent(); // HTTP 204
        }

        [HttpDelete("{id}")] // DELETE: api/employees/5
        public IActionResult Delete(int id)
        {
            var employee = EmployeeRepository.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
                return NotFound();

            // Referential integrity: امسح أي تعيينات المشروع الخاصة بالموظف ده قبل ما تمسحه
            EmployeeProjectRepository.Assignments.RemoveAll(a => a.EmployeeId == id);

            EmployeeRepository.Employees.Remove(employee);
            return NoContent();
        }
    }
}
