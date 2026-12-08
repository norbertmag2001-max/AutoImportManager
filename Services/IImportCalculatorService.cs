using AutoImportManager.Models;
using AutoImportManager.Models.ViewModels;

namespace AutoImportManager.Services;

/// <summary>
/// Az EU-n kívüli járműimport költségeit kiszámító szolgáltatás interfésze.
/// </summary>
public interface IImportCalculatorService
{
    /// <summary>
    /// Kiszámolja a megadott jármű tételes importköltségeit és veterán kedvezményét.
    /// </summary>
    /// <param name="car">A kalkuláció alapjául szolgáló jármű.</param>
    /// <param name="currentYear">Opcionális viszonyítási év determinisztikus teszteléshez.</param>
    ImportCalculationViewModel CalculateImportCosts(Car car, int? currentYear = null);
}
