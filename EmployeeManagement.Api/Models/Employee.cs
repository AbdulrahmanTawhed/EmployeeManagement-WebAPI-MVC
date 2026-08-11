using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        // Validation هنا مهمة عشان لو حد بعت request غلط (زي Postman) الـ API نفسها ترفضه
        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string EmployeeName { get; set; } = null!;

        [Required(ErrorMessage = "Age is required")]
        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65")]
        public int? EmployeeAge { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Range(1000, 1000000, ErrorMessage = "Salary must be greater than 1000")]
        public decimal? EmployeeSalary { get; set; }

        [Required(ErrorMessage = "Hire date is required")]
        public DateOnly? HireDate { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Please select a department")]
        public int? DepartmentId { get; set; }

        // بنخزن اسم القسم مباشرة جوة الـ Employee (Flattened)
        // بدل Navigation Property لأننا مش شغالين بـ EF Core
        public string? DepartmentName { get; set; }
    }
}
