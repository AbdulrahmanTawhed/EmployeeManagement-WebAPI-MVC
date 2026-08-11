using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string ProjectName { get; set; } = null!;

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        [Range(0, 100000000, ErrorMessage = "Budget must be a positive number")]
        public decimal? Budget { get; set; }
    }
}
