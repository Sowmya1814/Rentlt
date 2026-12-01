
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RentIt.Models;
using RentIt.Repositories;
using RentIt.Repositories.Interfaces;
using RentIt.Services;
using RentIt.Services.Interfaces;
using RentIt.Filters;
using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;

using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Azure Key Vault integration
var keyVaultUri = builder.Configuration["Azure:KeyVaultUri"];

if (!string.IsNullOrWhiteSpace(keyVaultUri))
{
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUri),
        new DefaultAzureCredential());
}

// Azure App Configuration integration
var appConfigEndpoint =
    builder.Configuration["Azure:AppConfigEndpoint"];

if (!string.IsNullOrWhiteSpace(appConfigEndpoint))
{
    builder.Configuration.AddAzureAppConfiguration(options =>
    {
        options.Connect(
            new Uri(appConfigEndpoint),
            new DefaultAzureCredential());
    });
}

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<LoggingActionFilter>();
});

builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<LoggingActionFilter>();
builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddHttpClient("RentItGateway", client =>
{
    client.BaseAddress = new Uri("http://localhost:5236/");
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPasswordHasher<ApplicationUser>,
    PasswordHasher<ApplicationUser>>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "RentIt.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Create the initial Admin account if it does not exist
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<ApplicationDbContext>();
    var passwordHasher =
        services.GetRequiredService<IPasswordHasher<ApplicationUser>>();

    var adminEmail = builder.Configuration["AdminSeed:Email"];
    var adminPassword = builder.Configuration["AdminSeed:Password"];
    var adminName = builder.Configuration["AdminSeed:FullName"];

    if (!string.IsNullOrWhiteSpace(adminEmail) &&
        !string.IsNullOrWhiteSpace(adminPassword) &&
        !string.IsNullOrWhiteSpace(adminName))
    {
        var adminExists = await context.ApplicationUsers
            .AnyAsync(u => u.Email == adminEmail);

        if (!adminExists)
        {
            var admin = new ApplicationUser
            {
                FullName = adminName,
                Email = adminEmail,
                Role = "Admin",
                PhoneNumber = null
            };

            admin.PasswordHash =
                passwordHasher.HashPassword(admin, adminPassword);

            context.ApplicationUsers.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "equipment-details",
    pattern: "equipment/{id:int}",
    defaults: new { controller = "Equipments", action = "Details" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
