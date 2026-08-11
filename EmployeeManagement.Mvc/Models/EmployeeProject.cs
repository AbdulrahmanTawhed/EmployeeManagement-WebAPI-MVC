using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Mvc.Models
{
    // بيمثل تعيين موظف على مشروع - نسخة موازية لنفس الموديل في مشروع الـ API
    public class EmployeeProject
    {
        [Required(ErrorMessage = "Please select an employee")]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Required(ErrorMessage = "Please select a project")]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
    }
}
