using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Employee
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Employee Code is required field")]
    [MaxLength(50, ErrorMessage = "Employee Code should not be more than 50 characters")]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full Name is required field")]
    [MaxLength(150, ErrorMessage = "Full Name should not be more than 150 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required field")]
    [MaxLength(150, ErrorMessage = "Email should not be more than 150 characters")]
    [EmailAddress(ErrorMessage = "Email should be a valid Email Id")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Designation is required field")]
    [MaxLength(100, ErrorMessage = "Designation should not be more than 100 characters")]
    public string Designation { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Organization? Organization { get; set; }
    public Department? Department { get; set; }
    public User? User { get; set; }
    public ICollection<Event>? OrganizedEvents { get; set; }
    public ICollection<EventRegistration>? EventRegistrations { get; set; }
    public ICollection<EventFeedback>? EventFeedbacks { get; set; }
}
