using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Mvc.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        [Display(Name = "Project Name")]
        public string ProjectName { get; set; } = null!;

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateOnly? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateOnly? EndDate { get; set; }

        [Range(0, 100000000, ErrorMessage = "Budget must be a positive number")]
        [Display(Name = "Budget")]
        public decimal? Budget { get; set; }
    }
}
