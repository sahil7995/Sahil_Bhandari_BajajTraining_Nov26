using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventRegistration
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    [Required]
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;

    public DateTime? CheckInTime { get; set; }

    [Required(ErrorMessage = "QrCodeToken is required field")]
    [MaxLength(255, ErrorMessage = "QrCodeToken should not be more than 255 characters")]
    public string QrCodeToken { get; set; } = string.Empty;

    public Event? Event { get; set; }
    public Employee? Employee { get; set; }
}
