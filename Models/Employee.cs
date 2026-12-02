using System.ComponentModel.DataAnnotations;

namespace EmployeeManangment.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(32)]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;
}
