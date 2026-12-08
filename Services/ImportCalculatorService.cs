using AutoImportManager.Models;
using AutoImportManager.Models.ViewModels;

namespace AutoImportManager.Services;

/// <summary>
/// Az EU-n kívüli autóimport szállítási, vám-, ÁFA- és honosítási költségeinek számítása.
/// </summary>
public class ImportCalculatorService : IImportCalculatorService
{
    private const decimal JapanShippingCostHuf = 650_000m;
    private const decimal UsaShippingCostHuf = 550_000m;
    private const decimal DefaultShippingCostHuf = 350_000m;

    private const decimal FixedRegistrationFeeHuf = 250_000m;
    private const decimal VeteranVatRate = 0.05m;
    private const decimal StandardCustomsRate = 0.10m;
    private const decimal StandardVatRate = 0.27m;
    private const int VeteranAgeThresholdYears = 30;

    /// <inheritdoc />
    public ImportCalculationViewModel CalculateImportCosts(Car car, int? currentYear = null)
    {
        ArgumentNullException.ThrowIfNull(car);

        if (car.BasePriceHuf < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(car), "A jármű alapára nem lehet negatív.");
        }

        // 1. Szállítási díj meghatározása származási ország szerint
        decimal shippingCostHuf = ResolveShippingCost(car.OriginCountry);

        // 2. Vám- és ÁFA-alap = külföldi alapár + szállítási díj
        decimal customsAndVatBase = car.BasePriceHuf + shippingCostHuf;

        // 3. Veterán státusz ellenőrzése (30 év vagy idősebb jármű esetén OT kedvezmény)
        int referenceYear = currentYear ?? DateTime.Now.Year;
        bool isVeteranImport = (referenceYear - car.Year) >= VeteranAgeThresholdYears;

        decimal customsDutyHuf;
        decimal vatHuf;

        if (isVeteranImport)
        {
            customsDutyHuf = 0m;
            vatHuf = Math.Round(customsAndVatBase * VeteranVatRate, 0);
        }
        else
        {
            customsDutyHuf = Math.Round(customsAndVatBase * StandardCustomsRate, 0);
            vatHuf = Math.Round((customsAndVatBase + customsDutyHuf) * StandardVatRate, 0);
        }

        // 4. Teljes becsült bekerülési költség összegzése
        decimal totalEstimatedCostHuf =
            car.BasePriceHuf +
            shippingCostHuf +
            customsDutyHuf +
            vatHuf +
            FixedRegistrationFeeHuf;

        return new ImportCalculationViewModel
        {
            Car = car,
            BasePriceHuf = car.BasePriceHuf,
            ShippingCostHuf = shippingCostHuf,
            CustomsDutyHuf = customsDutyHuf,
            VatHuf = vatHuf,
            RegistrationFeeHuf = FixedRegistrationFeeHuf,
            TotalEstimatedCostHuf = totalEstimatedCostHuf,
            IsVeteranImport = isVeteranImport
        };
    }

    private static decimal ResolveShippingCost(string? originCountry)
    {
        return originCountry?.Trim().ToUpperInvariant() switch
        {
            "JAPÁN" => JapanShippingCostHuf,
            "USA" => UsaShippingCostHuf,
            _ => DefaultShippingCostHuf
        };
    }
}
