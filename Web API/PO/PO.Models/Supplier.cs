using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PO.Models;

public class Supplier : Person
{
    [Key]
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Company name is a required field!")]
    [MaxLength(150, ErrorMessage = "Company name cannot exceed 150 characters!")]
    [Display(Name = "Company Name")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
