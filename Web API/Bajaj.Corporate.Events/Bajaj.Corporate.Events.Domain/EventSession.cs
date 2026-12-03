using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventSession
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Session Title is required field")]
    [MaxLength(200, ErrorMessage = "Session Title should not be more than 200 characters")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(150, ErrorMessage = "Speaker Name should not be more than 150 characters")]
    public string? SpeakerName { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [MaxLength(100, ErrorMessage = "Room or Track should not be more than 100 characters")]
    public string? RoomOrTrack { get; set; }

    public Event? Event { get; set; }
}
