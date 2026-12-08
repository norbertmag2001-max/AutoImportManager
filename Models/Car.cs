using System.ComponentModel.DataAnnotations;

namespace AutoImportManager.Models;

/// <summary>
/// Az EU-n kívülről importálható járművek törzsadatai és üzleti segédmetódusa.
/// </summary>
public class Car
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A márka megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A márka legfeljebb 100 karakter lehet.")]
    [Display(Name = "Márka")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "A modell megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A modell legfeljebb 100 karakter lehet.")]
    [Display(Name = "Modell")]
    public string Model { get; set; } = string.Empty;

    [Range(1950, 2026, ErrorMessage = "Az évjárat 1950 és 2026 közötti érték lehet.")]
    [Display(Name = "Évjárat")]
    public int Year { get; set; }

    [Required(ErrorMessage = "A származási ország megadása kötelező.")]
    [StringLength(50, ErrorMessage = "A származási ország legfeljebb 50 karakter lehet.")]
    [Display(Name = "Származási ország")]
    public string OriginCountry { get; set; } = string.Empty;

    [Range(0, 1000000000, ErrorMessage = "A külföldi alapár nem lehet negatív.")]
    [Display(Name = "Külföldi alapár (Ft)")]
    public decimal BasePriceHuf { get; set; }

    [Range(0, 20000, ErrorMessage = "A hengerűrtartalom 0 és 20 000 cm³ között lehet.")]
    [Display(Name = "Hengerűrtartalom (cm³)")]
    public int EngineCc { get; set; }

    [StringLength(500, ErrorMessage = "A kép URL legfeljebb 500 karakter lehet.")]
    [Display(Name = "Kép URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Elérhető")]
    public bool IsAvailable { get; set; } = true;

    // Navigációs property az adott autóhoz tartozó import megrendelésekhez
    public List<ImportOrder> Orders { get; set; } = new();

    /// <summary>
    /// Meghatározza, hogy a jármű a 30 éves vagy idősebb veterán (OT) import kategóriába esik-e.
    /// </summary>
    public bool IsVeteran() => DateTime.Now.Year - Year >= 30;
}
