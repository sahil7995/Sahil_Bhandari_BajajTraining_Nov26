using eCommerce.Domain.ViewModels;

namespace eCommerce.Domain.ViewModels;

public class CheckoutVM
{
    public List<YourCartVM> CartItems { get; set; } = new();
    public double GrandTotal { get; set; }
    public string RazorpayKeyId { get; set; } = string.Empty;
    public long AmountInPaise { get; set; }
    public string OrderDescription { get; set; } = string.Empty;
}
