using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PO.Models;

public class Seller : Person
{
    [Key]
    public int SellerId { get; set; }

    [Required(ErrorMessage = "Company name is a required field!")]
    [MaxLength(150, ErrorMessage = "Company name cannot exceed 150 characters!")]
    [Display(Name = "Company Name")]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(50, ErrorMessage = "Tax ID cannot exceed 50 characters!")]
    [Display(Name = "Tax ID")]
    public string? TaxId { get; set; }

    [JsonIgnore]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
