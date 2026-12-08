using System.ComponentModel.DataAnnotations;

namespace AutoImportManager.Models;

/// <summary>
/// Egy ügyfél által leadott autóimport megrendelés és a hozzá tartozó kalkulált költségek.
/// </summary>
public class ImportOrder
{
    public int Id { get; set; }

    [Display(Name = "Jármű")]
    public int CarId { get; set; }

    [Display(Name = "Jármű")]
    public Car? Car { get; set; }

    // ASP.NET Core Identity felhasználóhoz tartozó idegen kulcs és navigációs property
    [Required(ErrorMessage = "A felhasználó azonosítója kötelező.")]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "Felhasználó")]
    public AppUser? User { get; set; }

    [Required(ErrorMessage = "Az ügyfél nevének megadása kötelező.")]
    [StringLength(150, ErrorMessage = "Az ügyfél neve legfeljebb 150 karakter lehet.")]
    [Display(Name = "Ügyfél neve")]
    public string CustomerName { get; set; } = string.Empty;

    [Display(Name = "Szállítási költség (Ft)")]
    public decimal ShippingCostHuf { get; set; }

    [Display(Name = "Vám (Ft)")]
    public decimal CustomsDutyHuf { get; set; }

    [Display(Name = "ÁFA (Ft)")]
    public decimal VatHuf { get; set; }

    [Display(Name = "Regisztrációs díj (Ft)")]
    public decimal RegistrationFeeHuf { get; set; }

    [Display(Name = "Teljes becsült költség (Ft)")]
    public decimal TotalEstimatedCostHuf { get; set; }

    [Display(Name = "Veterán import")]
    public bool IsVeteranImport { get; set; }

    [Display(Name = "Állapot")]
    public OrderStatus Status { get; set; } = OrderStatus.Ajanlatkeres;

    [Display(Name = "Létrehozva")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
