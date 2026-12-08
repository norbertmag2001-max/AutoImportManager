using AutoImportManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutoImportManager.Data;

/// <summary>
/// Az alkalmazás ASP.NET Core Identity-vel bővített Entity Framework Core adatbázis-kontextusa.
/// </summary>
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Car> Cars { get; set; } = null!;
    public DbSet<ImportOrder> ImportOrders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Pénzügyi mezők pontosságának beállítása
        modelBuilder.Entity<Car>(entity =>
        {
            entity.Property(c => c.BasePriceHuf).HasPrecision(18, 2);
        });

        modelBuilder.Entity<ImportOrder>(entity =>
        {
            entity.Property(o => o.ShippingCostHuf).HasPrecision(18, 2);
            entity.Property(o => o.CustomsDutyHuf).HasPrecision(18, 2);
            entity.Property(o => o.VatHuf).HasPrecision(18, 2);
            entity.Property(o => o.RegistrationFeeHuf).HasPrecision(18, 2);
            entity.Property(o => o.TotalEstimatedCostHuf).HasPrecision(18, 2);

            // Egy autóhoz több import megrendelés tartozhat; aktív rendelés esetén ne törlődjön kaszkádolva az autó
            entity.HasOne(o => o.Car)
                  .WithMany(c => c.Orders)
                  .HasForeignKey(o => o.CarId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Egy felhasználóhoz több import megrendelés tartozhat
            entity.HasOne(o => o.User)
                  .WithMany(u => u.Orders)
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Kezdőadatok (Seed): 4 változatos EU-n kívüli jármű (köztük 30 évnél idősebb veterán is)
        modelBuilder.Entity<Car>().HasData(
            new Car
            {
                Id = 1,
                Brand = "Nissan",
                Model = "Skyline GT-R (R32)",
                Year = 1992,
                OriginCountry = "Japán",
                BasePriceHuf = 18500000m,
                EngineCc = 2568,
                ImageUrl = "https://images.unsplash.com/photo-1611312752514-9439fdba223d?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new Car
            {
                Id = 2,
                Brand = "Ford",
                Model = "Mustang GT",
                Year = 2021,
                OriginCountry = "USA",
                BasePriceHuf = 14200000m,
                EngineCc = 5038,
                ImageUrl = "https://images.unsplash.com/photo-1625231334168-35067f8853ed?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new Car
            {
                Id = 3,
                Brand = "Subaru",
                Model = "WRX STI",
                Year = 2020,
                OriginCountry = "Japán",
                BasePriceHuf = 11900000m,
                EngineCc = 2457,
                ImageUrl = "https://images.unsplash.com/photo-1530648006762-8d9578c273c4?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            },
            new Car
            {
                Id = 4,
                Brand = "Land Rover",
                Model = "Defender 110",
                Year = 2022,
                OriginCountry = "Egyéb",
                BasePriceHuf = 21500000m,
                EngineCc = 2996,
                ImageUrl = "https://images.unsplash.com/photo-1753030505007-98ceef668415?auto=format&fit=crop&w=900&q=80",
                IsAvailable = true
            }
        );
    }
}
