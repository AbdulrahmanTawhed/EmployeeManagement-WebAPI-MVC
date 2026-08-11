namespace EmployeeManagement.Mvc.ViewModels
{
    public class DepartmentSummaryVm
    {
        public string DepartmentName { get; set; } = null!;
        public int EmployeeCount { get; set; }
        public decimal TotalSalary { get; set; }
    }
}
