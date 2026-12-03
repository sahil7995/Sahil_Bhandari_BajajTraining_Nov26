using eCommerce.Application;
using eCommerce.Dal;
using eCommerce.Infrastructure;
using Microsoft.EntityFrameworkCore;
using eCommerce.Mvc.UI.Data;
using Microsoft.AspNetCore.Identity;
using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.CustomMiddlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ECommerceDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommConStr"));
});
builder.Services.AddDbContext<SecurityDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommConStr"));
});

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SecurityDbContext>();

builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();
builder.Services.AddSession(sessionConfig =>
{
    sessionConfig.Cookie.HttpOnly = true;
    sessionConfig.Cookie.IsEssential = true;
    
});

builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews(config =>
{
    config.Filters.Add(new BajajGlobalFilter());
});
builder.Services.AddRazorPages();
var app = builder.Build();

// 1. Global Exception Handler Middleware (Catches unhandled errors across entire pipeline, logs details, shows nice message)
app.UseMiddleware<GlobalExceptionMiddleware>();

// 2. Payment Gateway Maintenance Middleware (Pauses checkout/payment during maintenance while allowing browsing & cart viewing)
app.UseMiddleware<PaymentGatewayMaintenanceMiddleware>();

// 3. Custom Middlewares
app.UseMiddleware<LoggingMiddleware>();
app.Use(async (context, next) =>
{
    Console.WriteLine($"Before function middleware: {context.Request.Path}");
    await next();
    Console.WriteLine($"After function middleware: {context.Request.Path}");
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}







app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapRazorPages();

#region Seed Security Data
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
//Creating Users  - This block will get executed everytime the application starts/restarts. We are seeding the users
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    string adminUser = "admin@ecommerce.com";
    string adminPassword = "Welcome@123";
    if (await userManager.FindByEmailAsync(adminUser) == null)
    {
        var user = new ApplicationUser() { UserName = adminUser, Email = adminUser };
        await userManager.CreateAsync(user, adminPassword);
        await userManager.AddToRoleAsync(user, "Admin");
    }
}
#endregion

app.Run();


