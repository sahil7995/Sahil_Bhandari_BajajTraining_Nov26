using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PO.Models;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Product name is a required field!")]
    [MaxLength(150, ErrorMessage = "Product name cannot exceed 150 characters!")]
    [Display(Name = "Product Name")]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters!")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Unit price is a required field!")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0!")]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Stock quantity is a required field!")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative!")]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "CategoryId is a required field!")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Required(ErrorMessage = "SupplierId is a required field!")]
    public int SupplierId { get; set; }

    public Supplier? Supplier { get; set; }

    [JsonIgnore]
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
