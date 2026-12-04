using System.ComponentModel.DataAnnotations;

namespace CompanyManagementSystem.DTOs;

public class EmployeeRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999.99", ErrorMessage = "Salary must be greater than 0.")]
    public decimal Salary { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "DepartmentId must be a positive integer.")]
    public int DepartmentId { get; set; }
}
