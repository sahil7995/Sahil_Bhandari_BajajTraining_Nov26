using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventCategory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Category Name is required field")]
    [MaxLength(100, ErrorMessage = "Category Name should not be more than 100 characters")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(7, ErrorMessage = "ColorCode should not be more than 7 characters")]
    public string? ColorCode { get; set; }

    [MaxLength(50, ErrorMessage = "Icon should not be more than 50 characters")]
    public string? Icon { get; set; }

    public Organization? Organization { get; set; }
    public ICollection<Event>? Events { get; set; }
}
