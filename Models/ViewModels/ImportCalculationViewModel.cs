using System.ComponentModel.DataAnnotations;

namespace AutoImportManager.Models.ViewModels;

/// <summary>
/// A jármű részletes importköltség-kalkulációját megjelenítő ViewModel.
/// </summary>
public class ImportCalculationViewModel
{
    public Car Car { get; set; } = new();

    [Display(Name = "Külföldi alapár (Ft)")]
    public decimal BasePriceHuf { get; set; }

    [Display(Name = "Szállítási díj (Ft)")]
    public decimal ShippingCostHuf { get; set; }

    [Display(Name = "Vám (Ft)")]
    public decimal CustomsDutyHuf { get; set; }

    [Display(Name = "ÁFA (Ft)")]
    public decimal VatHuf { get; set; }

    [Display(Name = "Honosítási és regisztrációs díj (Ft)")]
    public decimal RegistrationFeeHuf { get; set; }

    [Display(Name = "Teljes becsült költség (Ft)")]
    public decimal TotalEstimatedCostHuf { get; set; }

    [Display(Name = "Veterán (OT) import")]
    public bool IsVeteranImport { get; set; }
}
