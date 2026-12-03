using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using eCommerce.Mvc.UI.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers;

[Area("Carts")]
public class HomeController(
    CartsService _cartsService,
    CartItemsService _cartItemsService,
    CommonQueriesService _commonQueriesService,
    IConfiguration _configuration) : Controller
{
    // ------------------------------------------------------------------ //
    //  HELPER: Get CartId from session
    // ------------------------------------------------------------------ //
    private int GetCartId() => Convert.ToInt32(HttpContext.Session.GetInt32("CartId"));

    // ------------------------------------------------------------------ //
    //  VIEW: Your Cart
    // ------------------------------------------------------------------ //
    public async Task<IActionResult> YourCart()
    {
        if (HttpContext.Request.Query.ContainsKey("maintenance"))
        {
            TempData["CartError"] = "Payment gateway is currently undergoing scheduled maintenance. New checkouts are temporarily paused, but your cart items are safe and product browsing is fully active!";
        }

        var myCartItems = await _commonQueriesService.GetYourCartItemsAsync(GetCartId());
        return View(myCartItems);
    }

    // ------------------------------------------------------------------ //
    //  ADD TO CART
    // ------------------------------------------------------------------ //
    [CheckStockBeforeAddToCartFilter]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, int size = 7)
    {
        if (HttpContext.Session.GetInt32("CartId") == null)
        {
            Cart cart = new Cart()
            {
                CartDate = DateTime.Now,
                CustomerId = 1
            };
            await _cartsService.CreateNewCart(cart);
            HttpContext.Session.SetInt32("CartId", cart.CartId);
        }

        CartItem cartItem = new CartItem()
        {
            CartId = GetCartId(),
            ProductId = productId,
            Quantity = Math.Clamp(quantity, 1, 10),
            Size = size
        };
        int result = await _cartItemsService.AddNewCartItem(cartItem);
        if (result > 0)
        {
            TempData["CartMessage"] = "Product added to cart successfully!";
            return RedirectToAction("YourCart");
        }
        return View();
    }

    // ------------------------------------------------------------------ //
    //  UPDATE QUANTITY (+ / -)
    // ------------------------------------------------------------------ //
    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int delta)
    {
        var cartItems = await _cartItemsService.GetCartItemsByCartId(GetCartId());
        var item = cartItems.FirstOrDefault(ci => ci.CartItemId == cartItemId);
        if (item != null)
        {
            int newQty = Math.Clamp(item.Quantity + delta, 1, 10);
            item.Quantity = newQty;
            await _cartItemsService.UpdateCartItem(item);
        }
        return RedirectToAction("YourCart");
    }

    // ------------------------------------------------------------------ //
    //  REMOVE SINGLE ITEM
    // ------------------------------------------------------------------ //
    public async Task<IActionResult> RemoveCartItem(int cartItemId)
    {
        await _cartItemsService.RemoveCartItem(cartItemId);
        TempData["CartMessage"] = "Item removed from cart.";
        return RedirectToAction("YourCart");
    }

    // ------------------------------------------------------------------ //
    //  EMPTY CART (remove all items)
    // ------------------------------------------------------------------ //
    public async Task<IActionResult> EmptyMyCart()
    {
        int cartId = GetCartId();
        if (cartId > 0)
        {
            var items = await _cartItemsService.GetCartItemsByCartId(cartId);
            foreach (var item in items)
            {
                await _cartItemsService.RemoveCartItem(item.CartItemId);
            }
        }
        TempData["CartMessage"] = "Your cart has been emptied.";
        return RedirectToAction("YourCart");
    }

    // ------------------------------------------------------------------ //
    //  CHECKOUT — Initiate Razorpay
    // ------------------------------------------------------------------ //
    public async Task<IActionResult> Checkout()
    {
        int cartId = GetCartId();
        if (cartId == 0)
            return RedirectToAction("YourCart");

        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId);
        if (!items.Any())
            return RedirectToAction("YourCart");

        double total = items.Sum(i => i.TotalPrice);
        // Amount in paise for Razorpay
        long amountInPaise = (long)(total * 100);

        var razorpayKeyId = _configuration["Razorpay:KeyId"] ?? "rzp_test_placeholder";

        var vm = new CheckoutVM
        {
            CartItems = items,
            GrandTotal = total,
            RazorpayKeyId = razorpayKeyId,
            AmountInPaise = amountInPaise,
            OrderDescription = $"ShopEase Order — Cart #{cartId}"
        };
        return View(vm);
    }

    // ------------------------------------------------------------------ //
    //  PAYMENT SUCCESS — Show Invoice
    // ------------------------------------------------------------------ //
    [HttpPost]
    public async Task<IActionResult> PaymentSuccess(string razorpay_payment_id, string razorpay_order_id, string razorpay_signature)
    {
        int cartId = GetCartId();
        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId);
        double total = items.Sum(i => i.TotalPrice);

        var vm = new InvoiceVM
        {
            InvoiceNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}",
            InvoiceDate = DateTime.Now,
            PaymentId = razorpay_payment_id,
            CartItems = items,
            GrandTotal = total,
            CustomerName = User.Identity?.Name ?? "Guest Customer",
            CustomerEmail = User.Identity?.Name ?? "guest@shopease.in"
        };

        // Clear the cart after successful payment
        if (cartId > 0)
        {
            var allItems = await _cartItemsService.GetCartItemsByCartId(cartId);
            foreach (var item in allItems)
                await _cartItemsService.RemoveCartItem(item.CartItemId);
        }
        HttpContext.Session.Remove("CartId");

        return View("Invoice", vm);
    }
}
