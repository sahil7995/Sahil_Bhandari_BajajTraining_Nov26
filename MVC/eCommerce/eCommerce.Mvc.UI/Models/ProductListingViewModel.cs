using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Models;

public class ProductListingViewModel
{
    public List<Product> Products { get; set; } = [];
    public string? SearchTerm { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int? CategoryId { get; set; }
}
