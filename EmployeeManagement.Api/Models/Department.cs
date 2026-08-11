using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string DepartmentName { get; set; } = null!;

        [StringLength(150, ErrorMessage = "Location must be 150 characters or fewer")]
        public string? Location { get; set; }

        [Range(0, 100000000, ErrorMessage = "Budget must be a positive number")]
        public decimal? Budget { get; set; }
    }
}
