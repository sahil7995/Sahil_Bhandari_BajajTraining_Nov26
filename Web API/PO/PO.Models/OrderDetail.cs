using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PO.Models;

public class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }

    [Required(ErrorMessage = "OrderId is a required field!")]
    public int OrderId { get; set; }

    [JsonIgnore]
    public Order? Order { get; set; }

    [Required(ErrorMessage = "ProductId is a required field!")]
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Required(ErrorMessage = "Quantity is a required field!")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1!")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit price is a required field!")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0!")]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100!")]
    public decimal Discount { get; set; }
}
