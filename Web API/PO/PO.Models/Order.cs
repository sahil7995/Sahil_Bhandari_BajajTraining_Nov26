using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Order date is a required field!")]
    [Display(Name = "Order Date")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "Required Date")]
    public DateTime? RequiredDate { get; set; }

    [Display(Name = "Shipped Date")]
    public DateTime? ShippedDate { get; set; }

    [Required(ErrorMessage = "Order status is a required field!")]
    [MaxLength(50, ErrorMessage = "Order status cannot exceed 50 characters!")]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Pending";

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Total amount cannot be negative!")]
    [Display(Name = "Total Amount")]
    public decimal TotalAmount { get; set; }

    [Required(ErrorMessage = "CustomerId is a required field!")]
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    [Required(ErrorMessage = "SellerId is a required field!")]
    public int SellerId { get; set; }

    public Seller? Seller { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
