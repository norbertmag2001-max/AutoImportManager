using AutoImportManager.Data;
using AutoImportManager.Models;
using AutoImportManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoImportManager.Controllers;

/// <summary>
/// Az importálható autók katalógusát, a költségkalkulációt és az adminisztrátori autókezelést (CRUD) kiszolgáló vezérlő.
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
    /// Adminisztrátorok a nem elérhető járműveket is látják a kezeléshez.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? origin, bool onlyVeteran = false)
    {
        bool isAdmin = User.IsInRole("Admin");

        IQueryable<Car> query = _context.Cars.AsNoTracking();
        if (!isAdmin)
        {
            query = query.Where(c => c.IsAvailable);
        }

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

        IQueryable<Car> originsQuery = _context.Cars.AsNoTracking();
        if (!isAdmin)
        {
            originsQuery = originsQuery.Where(c => c.IsAvailable);
        }

        List<string> origins = await originsQuery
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

    /// <summary>
    /// Új importautó felvétele űrlap megjelenítése (csak Admin).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new Car
        {
            Year = 2020,
            OriginCountry = "Japán",
            IsAvailable = true
        });
    }

    /// <summary>
    /// Új importautó mentése az adatbázisba (csak Admin).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Brand,Model,Year,OriginCountry,BasePriceHuf,EngineCc,ImageUrl,IsAvailable")] Car car)
    {
        if (!ModelState.IsValid)
        {
            return View(car);
        }

        car.Brand = car.Brand.Trim();
        car.Model = car.Model.Trim();
        car.OriginCountry = car.OriginCountry.Trim();
        car.ImageUrl = string.IsNullOrWhiteSpace(car.ImageUrl) ? null : car.ImageUrl.Trim();

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"A jármű ({car.Brand} {car.Model}) sikeresen hozzáadva a kínálathoz.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Meglévő importautó szerkesztési űrlapja (csak Admin).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        Car? car = await _context.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        return View(car);
    }

    /// <summary>
    /// Meglévő importautó adatainak frissítése (csak Admin).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Brand,Model,Year,OriginCountry,BasePriceHuf,EngineCc,ImageUrl,IsAvailable")] Car car)
    {
        if (id != car.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(car);
        }

        Car? existingCar = await _context.Cars.FindAsync(id);
        if (existingCar is null)
        {
            return NotFound();
        }

        existingCar.Brand = car.Brand.Trim();
        existingCar.Model = car.Model.Trim();
        existingCar.Year = car.Year;
        existingCar.OriginCountry = car.OriginCountry.Trim();
        existingCar.BasePriceHuf = car.BasePriceHuf;
        existingCar.EngineCc = car.EngineCc;
        existingCar.ImageUrl = string.IsNullOrWhiteSpace(car.ImageUrl) ? null : car.ImageUrl.Trim();
        existingCar.IsAvailable = car.IsAvailable;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"A jármű ({existingCar.Brand} {existingCar.Model}) adatai frissítve.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Jármű törlésének megerősítő oldala (csak Admin).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        Car? car = await _context.Cars
            .AsNoTracking()
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (car is null)
        {
            return NotFound();
        }

        ViewBag.HasOrders = car.Orders.Any();
        return View(car);
    }

    /// <summary>
    /// Jármű végleges törlése az adatbázisból (csak Admin). Meglévő megrendelés esetén védett.
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Car? car = await _context.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        bool hasOrders = await _context.ImportOrders.AnyAsync(o => o.CarId == id);
        if (hasOrders)
        {
            TempData["ErrorMessage"] = $"A jármű ({car.Brand} {car.Model}) nem törölhető, mert már tartozik hozzá megrendelés. Állítsa nem elérhetőre a szerkesztésnél.";
            return RedirectToAction(nameof(Index));
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"A jármű ({car.Brand} {car.Model}) sikeresen törölve lett.";
        return RedirectToAction(nameof(Index));
    }
}
