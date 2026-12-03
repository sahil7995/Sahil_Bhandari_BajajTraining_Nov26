using eCommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters;

/// <summary>
/// Action Filter to verify product stock availability before allowing an item to be added to the cart.
/// If the product is out of stock or the requested quantity exceeds available stock,
/// it blocks the action from executing and redirects the user with a friendly error message.
/// </summary>
public class CheckStockBeforeAddToCartFilterAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var logger = context.HttpContext.RequestServices.GetService<ILogger<CheckStockBeforeAddToCartFilterAttribute>>();
        var productsService = context.HttpContext.RequestServices.GetRequiredService<ProductsService>();

        int productId = 0;
        int requestedQuantity = 1;

        // Retrieve productId from action arguments or query/route
        if (context.ActionArguments.TryGetValue("productId", out var pidObj) && pidObj is int pId)
        {
            productId = pId;
        }

        // Retrieve requested quantity (default is 1)
        if (context.ActionArguments.TryGetValue("quantity", out var qtyObj) && qtyObj is int qty)
        {
            requestedQuantity = qty > 0 ? qty : 1;
        }

        if (productId > 0)
        {
            var product = await productsService.GetProductDetailsAsync(productId);

            if (product == null)
            {
                logger?.LogWarning("[CheckStockFilter] Product with ID {ProductId} not found.", productId);
                SetTempDataMessage(context, "The requested product was not found.");
                context.Result = new RedirectToActionResult("YourCart", "Home", new { area = "Carts" });
                return;
            }

            // 1. Check if the product is completely out of stock
            if (product.Quantity <= 0)
            {
                logger?.LogWarning("[CheckStockFilter] Out of stock: '{ProductName}' (ID: {ProductId}). AddToCart action blocked.",
                    product.ProductName, productId);

                SetTempDataMessage(context, $"Sorry, '{product.ProductName}' is currently OUT OF STOCK and cannot be added to your cart.");
                context.Result = new RedirectToActionResult("YourCart", "Home", new { area = "Carts" });
                return;
            }

            // 2. Check if the customer requested more units than are in stock
            if (requestedQuantity > product.Quantity)
            {
                logger?.LogWarning("[CheckStockFilter] Insufficient stock for '{ProductName}'. Requested: {Requested}, Available: {Available}.",
                    product.ProductName, requestedQuantity, product.Quantity);

                SetTempDataMessage(context, $"Only {product.Quantity} unit(s) of '{product.ProductName}' are in stock. You requested {requestedQuantity}.");
                context.Result = new RedirectToActionResult("YourCart", "Home", new { area = "Carts" });
                return;
            }

            logger?.LogInformation("[CheckStockFilter] Stock check passed for '{ProductName}' (Available: {Available}, Requested: {Requested}).",
                product.ProductName, product.Quantity, requestedQuantity);
        }

        // Stock check passed -> Proceed to execute AddToCart action
        await next();
    }

    private static void SetTempDataMessage(ActionExecutingContext context, string message)
    {
        if (context.Controller is Controller controller)
        {
            controller.TempData["CartError"] = message;
        }
    }
}
