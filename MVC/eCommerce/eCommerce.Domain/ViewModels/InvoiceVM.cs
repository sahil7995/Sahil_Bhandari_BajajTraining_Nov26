namespace eCommerce.Domain.ViewModels;

public class InvoiceVM
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public string PaymentId { get; set; } = string.Empty;
    public List<YourCartVM> CartItems { get; set; } = new();
    public double GrandTotal { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public double Tax => GrandTotal * 0.18;
    public double SubTotal => GrandTotal - Tax;
}
