using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models
{
    // بيمثل تعيين موظف على مشروع (علاقة Many-to-Many بين Employee و Project)
    // مفيش EF Core هنا، فبنخزن الاسمين "مسطّحين" (Flattened) عشان الـ MVC يقدر يعرضهم من غير Join
    public class EmployeeProject
    {
        [Required(ErrorMessage = "Employee is required")]
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Required(ErrorMessage = "Project is required")]
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
    }
}
