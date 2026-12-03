using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Event
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int VenueId { get; set; }

    [Required]
    public int OrganizerId { get; set; }

    [Required(ErrorMessage = "Event Title is required field")]
    [MaxLength(200, ErrorMessage = "Event Title should not be more than 200 characters")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(255, ErrorMessage = "BannerUrl should not be more than 255 characters")]
    public string? BannerUrl { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    public DateTime? RegistrationDeadline { get; set; }

    public int? MaxAttendees { get; set; }

    [Required]
    public EventStatus Status { get; set; } = EventStatus.Draft;

    public bool IsMandatory { get; set; } = false;

    public Organization? Organization { get; set; }
    public EventCategory? Category { get; set; }
    public Venue? Venue { get; set; }
    public Employee? Organizer { get; set; }

    public ICollection<EventSession>? Sessions { get; set; }
    public ICollection<EventRegistration>? Registrations { get; set; }
    public ICollection<EventFeedback>? Feedbacks { get; set; }
}
