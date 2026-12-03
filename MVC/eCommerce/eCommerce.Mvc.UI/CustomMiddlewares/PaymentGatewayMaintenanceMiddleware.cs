using System.Text.Json;

namespace eCommerce.Mvc.UI.CustomMiddlewares;

/// <summary>
/// Custom Middleware that intercepts checkout and payment requests during scheduled payment gateway maintenance.
/// While checkout/payment is paused, customers can still freely browse products, view details, search, and manage their cart.
/// </summary>
public class PaymentGatewayMaintenanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PaymentGatewayMaintenanceMiddleware> _logger;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Static toggle allowing developers to enable/disable maintenance mode dynamically at runtime.
    /// Defaults to false unless configured in appsettings.json or enabled in code.
    /// </summary>
    public static bool ForceMaintenanceMode { get; set; } = false;

    public PaymentGatewayMaintenanceMiddleware(
        RequestDelegate next,
        ILogger<PaymentGatewayMaintenanceMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if maintenance mode is enabled in appsettings.json or via static toggle
        bool isUnderMaintenance = ForceMaintenanceMode ||
                                  _configuration.GetValue<bool>("PaymentGateway:IsUnderMaintenance", false);

        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

        // Determine if request targets checkout or payment endpoints
        bool isCheckoutOrPayment =
            path.Contains("/carts/home/checkout") ||
            path.Contains("/carts/home/paymentsuccess") ||
            path.EndsWith("/checkout") ||
            path.EndsWith("/payment");

        if (isUnderMaintenance && isCheckoutOrPayment)
        {
            string friendlyNotice = _configuration["PaymentGateway:MaintenanceMessage"]
                ?? "Our payment gateway partner is currently undergoing scheduled maintenance. New checkouts and payments are temporarily paused. Your cart items are saved, and you can continue browsing all products!";

            _logger.LogWarning("[PaymentGatewayMaintenanceMiddleware] Paused checkout/payment request to '{Path}' due to scheduled gateway maintenance.", path);

            // API / AJAX response
            bool isAjaxOrJson = context.Request.Headers.Accept.ToString().Contains("application/json") ||
                               context.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (isAjaxOrJson)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";

                var jsonResponse = new
                {
                    statusCode = 503,
                    status = "Payment Gateway Maintenance",
                    message = friendlyNotice
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(jsonResponse));
                return;
            }

            // Browser response: redirect back to YourCart with a maintenance query indicator
            context.Response.Redirect("/Carts/Home/YourCart?maintenance=true");
            return;
        }

        // Allow all other requests (browsing products, viewing categories, viewing cart, etc.) to continue unimpeded
        await _next(context);
    }
}
