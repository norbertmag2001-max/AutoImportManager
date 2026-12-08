using AutoImportManager.Data;
using AutoImportManager.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// SQLite adatbázis-kapcsolat és AppDbContext regisztrációja
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("A 'Default' adatbázis-kapcsolati karakterlánc nem található.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Üzleti szolgáltatások regisztrációja (Scoped)
builder.Services.AddScoped<IImportCalculatorService, ImportCalculatorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
