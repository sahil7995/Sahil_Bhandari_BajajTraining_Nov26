using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Venue
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Venue Name is required field")]
    [MaxLength(150, ErrorMessage = "Venue Name should not be more than 150 characters")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public LocationType LocationType { get; set; }

    [Required(ErrorMessage = "Address or Link is required field")]
    [MaxLength(255, ErrorMessage = "Address or Link should not be more than 255 characters")]
    public string AddressOrLink { get; set; } = string.Empty;

    public int? MaxCapacity { get; set; }

    public Organization? Organization { get; set; }
    public ICollection<Event>? Events { get; set; }
}
