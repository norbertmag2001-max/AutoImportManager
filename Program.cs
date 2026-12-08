using AutoImportManager.Data;
using AutoImportManager.Models;
using AutoImportManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC vezérlők és nézetek + globális CSRF védelem (AutoValidateAntiforgeryTokenAttribute)
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// SQLite adatbázis-kapcsolat és AppDbContext regisztrációja
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("A 'Default' adatbázis-kapcsolati karakterlánc nem található.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// ASP.NET Core Identity és szerepkör-alapú jogosultságkezelés konfigurálása
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.User.RequireUniqueEmail = true;

    // Brute-force elleni fiókzárolás (5 sikertelen próba után 15 perc)
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Hitelesítési cookie útvonalainak beállítása saját MVC AccountController-hez
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Denied";
});

// Üzleti szolgáltatások regisztrációja (Scoped)
builder.Services.AddScoped<IImportCalculatorService, ImportCalculatorService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Indításkori szerepkör- és Admin felhasználó seedelés
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<AppUser>>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    string[] roles = ["Admin", "Customer"];
    foreach (string role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    const string adminEmail = "admin@autoimport.hu";
    string? adminPassword = app.Configuration["Seed:AdminPassword"];

    if (string.IsNullOrWhiteSpace(adminPassword))
    {
        logger.LogWarning("A 'Seed:AdminPassword' érték nincs beállítva (user-secrets), az admin felhasználó seedelése kihagyva.");
    }
    else
    {
        AppUser? adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Rendszergazda",
                EmailConfirmed = true
            };

            IdentityResult createAdminResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (createAdminResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            else
            {
                logger.LogError(
                    "Nem sikerült létrehozni az admin felhasználót: {Errors}",
                    string.Join(", ", createAdminResult.Errors.Select(e => e.Description)));
            }
        }
        else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
