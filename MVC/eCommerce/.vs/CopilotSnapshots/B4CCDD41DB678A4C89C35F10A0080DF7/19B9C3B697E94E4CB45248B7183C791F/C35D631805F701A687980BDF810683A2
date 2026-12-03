using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers
{
    [Area("Products")]
    public class HomeController : Controller
    {
        private const int PageSize = 8;
        private readonly ProductsService _productsService;
        private readonly IMemoryCache _memoryCache;
        private const string ProductsCacheKey = "AllProductsCache";

        public HomeController(ProductsService productsService, IMemoryCache memoryCache)
        {
            _productsService = productsService;
            _memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            return View(await CreateListingAsync(search, null, page));
        }

        public async Task<IActionResult> CatWiseProducts(int id, string? search, int page = 1)
        {
            ViewBag.PageTitle = "Products in selected category";
            return View("Index", await CreateListingAsync(search, id, page));
        }

        [HttpGet]
        public async Task<IActionResult> FilterProducts(string? search, int? categoryId, int page = 1)
        {
            var model = await CreateListingAsync(search, categoryId, page);
            return PartialView("_ProductResults", model);
        }

        public async Task<IActionResult> Details(int id)
        {
            // For details, we try to get from cache first
            var products = await GetCachedProductsAsync();
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                product = await _productsService.GetProductDetailsAsync(id);
            }
            return View(product);
        }

        private async Task<ProductListingViewModel> CreateListingAsync(string? search, int? categoryId, int page)
        {
            var products = await GetCachedProductsAsync();
            IEnumerable<Product> filteredProducts = products;

            if (categoryId.HasValue)
            {
                filteredProducts = filteredProducts.Where(product => product.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                filteredProducts = filteredProducts.Where(product =>
                    product.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.ShoeType.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (product.Category?.CategoryName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            var matchingProducts = filteredProducts.ToList();
            var totalPages = (int)Math.Ceiling(matchingProducts.Count / (double)PageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            return new ProductListingViewModel
            {
                Products = matchingProducts.Skip((page - 1) * PageSize).Take(PageSize).ToList(),
                SearchTerm = search,
                Page = page,
                PageSize = PageSize,
                TotalCount = matchingProducts.Count,
                TotalPages = totalPages,
                CategoryId = categoryId
            };
        }

        private async Task<List<Product>> GetCachedProductsAsync()
        {
            if (!_memoryCache.TryGetValue(ProductsCacheKey, out List<Product>? products) || products == null)
            {
                products = await _productsService.GetAllProductsAsync();
                var options = new MemoryCacheEntryOptions()
                {
                    AbsoluteExpiration = DateTime.Now.AddMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(2)
                };
                _memoryCache.Set(ProductsCacheKey, products, options);
            }
            return products;
        }
    }
}
