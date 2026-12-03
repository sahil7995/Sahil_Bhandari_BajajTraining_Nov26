using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Department
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Department Name is required field")]
    [MaxLength(100, ErrorMessage = "Department Name should not be more than 100 characters")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Department Code should not be more than 20 characters")]
    public string? Code { get; set; }

    public Organization? Organization { get; set; }
    public ICollection<Employee>? Employees { get; set; }
}
