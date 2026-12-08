using AutoImportManager.Data;
using AutoImportManager.Models;
using AutoImportManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoImportManager.Controllers;

/// <summary>
/// Az importálható autók katalógusát és a részletes költségkalkulációt kiszolgáló vezérlő.
/// </summary>
public class CarsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IImportCalculatorService _calculatorService;

    public CarsController(AppDbContext context, IImportCalculatorService calculatorService)
    {
        _context = context;
        _calculatorService = calculatorService;
    }

    /// <summary>
    /// Az elérhető autók listázása márka/modell keresővel, származási ország és veterán szűrővel.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? origin, bool onlyVeteran = false)
    {
        IQueryable<Car> query = _context.Cars
            .AsNoTracking()
            .Where(c => c.IsAvailable);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Brand.ToLower().Contains(term) ||
                c.Model.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(origin))
        {
            string selectedOrigin = origin.Trim();
            query = query.Where(c => c.OriginCountry == selectedOrigin);
        }

        if (onlyVeteran)
        {
            // SQLite-ra fordítható kifejezés: (aktuális év - Year >= 30) <=> (Year <= aktuális év - 30)
            int veteranCutoffYear = DateTime.Now.Year - 30;
            query = query.Where(c => c.Year <= veteranCutoffYear);
        }

        List<Car> cars = await query
            .OrderBy(c => c.Brand)
            .ThenBy(c => c.Model)
            .ToListAsync();

        List<string> origins = await _context.Cars
            .AsNoTracking()
            .Where(c => c.IsAvailable)
            .Select(c => c.OriginCountry)
            .Distinct()
            .OrderBy(o => o)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Origin = origin;
        ViewBag.OnlyVeteran = onlyVeteran;
        ViewBag.Origins = origins;

        return View(cars);
    }

    /// <summary>
    /// A kiválasztott jármű adatainak és tételes importköltség-kalkulációjának megjelenítése.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        Car? car = await _context.Cars
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (car is null)
        {
            return NotFound();
        }

        var calculation = _calculatorService.CalculateImportCosts(car);
        return View(calculation);
    }
}
