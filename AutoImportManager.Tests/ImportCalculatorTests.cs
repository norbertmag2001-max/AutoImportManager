using AutoImportManager.Models;
using AutoImportManager.Services;

namespace AutoImportManager.Tests;

/// <summary>
/// Az ImportCalculatorService üzleti szabályait (normál és 30+ éves veterán import) ellenőrző egységtesztek.
/// </summary>
public class ImportCalculatorTests
{
    private readonly ImportCalculatorService _calculatorService = new();

    [Fact]
    public void CalculateImportCosts_29YearsOldCar_AppliesStandardCustomsAndVat()
    {
        // Arrange: 29 éves (nem veterán) japán jármű 2026-os viszonyítási évvel
        var car = new Car
        {
            Id = 10,
            Brand = "Toyota",
            Model = "Supra",
            Year = 1997,
            OriginCountry = "Japán",
            BasePriceHuf = 10_000_000m,
            EngineCc = 2997
        };
        const int referenceYear = 2026; // 2026 - 1997 = 29 év

        // Act
        var result = _calculatorService.CalculateImportCosts(car, referenceYear);

        // Assert
        Assert.False(result.IsVeteranImport);
        Assert.Equal(650_000m, result.ShippingCostHuf);
        Assert.Equal(1_065_000m, result.CustomsDutyHuf);      // (10 000 000 + 650 000) * 10%
        Assert.Equal(3_163_050m, result.VatHuf);              // (10 650 000 + 1 065 000) * 27%
        Assert.Equal(250_000m, result.RegistrationFeeHuf);
        Assert.Equal(15_128_050m, result.TotalEstimatedCostHuf);
    }

    [Fact]
    public void CalculateImportCosts_30YearsOldBoundaryCar_AppliesVeteranExemption()
    {
        // Arrange: Pontosan 30 éves (határérték, veterán OT) japán jármű 2026-os viszonyítási évvel
        var car = new Car
        {
            Id = 11,
            Brand = "Nissan",
            Model = "Skyline GT-R",
            Year = 1996,
            OriginCountry = "Japán",
            BasePriceHuf = 10_000_000m,
            EngineCc = 2568
        };
        const int referenceYear = 2026; // 2026 - 1996 = 30 év

        // Act
        var result = _calculatorService.CalculateImportCosts(car, referenceYear);

        // Assert
        Assert.True(result.IsVeteranImport);
        Assert.Equal(650_000m, result.ShippingCostHuf);
        Assert.Equal(0m, result.CustomsDutyHuf);              // Veterán kedvezmény: 0% vám
        Assert.Equal(532_500m, result.VatHuf);                // (10 000 000 + 650 000) * 5%
        Assert.Equal(250_000m, result.RegistrationFeeHuf);
        Assert.Equal(11_432_500m, result.TotalEstimatedCostHuf);
    }

    [Theory]
    [InlineData("Japán", 1997, 2026, 8_000_000, false, 650_000, 865_000, 2_569_050, 12_334_050)]
    [InlineData("USA", 1996, 2026, 8_000_000, true, 550_000, 0, 427_500, 9_227_500)]
    [InlineData("USA", 2021, 2026, 14_000_000, false, 550_000, 1_455_000, 4_321_350, 20_576_350)]
    [InlineData("Egyéb", 1990, 2026, 10_000_000, true, 350_000, 0, 517_500, 11_117_500)]
    public void CalculateImportCosts_VariousOriginsAndAges_CalculatesExpectedBreakdown(
        string originCountry,
        int carYear,
        int currentYear,
        int basePrice,
        bool expectedVeteran,
        int expectedShipping,
        int expectedCustoms,
        int expectedVat,
        int expectedTotal)
    {
        // Arrange
        var car = new Car
        {
            Brand = "Teszt",
            Model = "Modell",
            Year = carYear,
            OriginCountry = originCountry,
            BasePriceHuf = basePrice,
            EngineCc = 2500
        };

        // Act
        var result = _calculatorService.CalculateImportCosts(car, currentYear);

        // Assert
        Assert.Equal(expectedVeteran, result.IsVeteranImport);
        Assert.Equal((decimal)expectedShipping, result.ShippingCostHuf);
        Assert.Equal((decimal)expectedCustoms, result.CustomsDutyHuf);
        Assert.Equal((decimal)expectedVat, result.VatHuf);
        Assert.Equal(250_000m, result.RegistrationFeeHuf);
        Assert.Equal((decimal)expectedTotal, result.TotalEstimatedCostHuf);
    }
}
