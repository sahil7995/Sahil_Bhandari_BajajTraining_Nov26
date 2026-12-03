using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PO.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category name is a required field!")]
    [MaxLength(100, ErrorMessage = "Category name cannot exceed 100 characters!")]
    [Display(Name = "Category Name")]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters!")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
