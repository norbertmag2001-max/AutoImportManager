using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AutoImportManager.Data;
using AutoImportManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoImportManager.Services;

/// <summary>
/// A megrendelések üzleti folyamatát, az állapotgép-validációt és az XML vámadatlap generálását megvalósító szolgáltatás.
/// </summary>
public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IImportCalculatorService _calculatorService;

    public OrderService(AppDbContext context, IImportCalculatorService calculatorService)
    {
        _context = context;
        _calculatorService = calculatorService;
    }

    /// <inheritdoc />
    public async Task<(bool Success, string? ErrorMessage, ImportOrder? Order)> CreateOrderAsync(int carId, string userId)
    {
        Car? car = await _context.Cars
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == carId);

        if (car is null)
        {
            return (false, "A kiválasztott jármű nem található.", null);
        }

        if (!car.IsAvailable)
        {
            return (false, "Ez a jármű jelenleg nem elérhető megrendelésre.", null);
        }

        AppUser? user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
        {
            return (false, "A felhasználói fiók nem található.", null);
        }

        // A költségek szerveroldali újraszámítása ár-manipuláció ellen
        var calculation = _calculatorService.CalculateImportCosts(car);

        string customerName = !string.IsNullOrWhiteSpace(user.FullName)
            ? user.FullName
            : (user.Email ?? user.UserName ?? "Ügyfél");

        var order = new ImportOrder
        {
            CarId = car.Id,
            UserId = user.Id,
            CustomerName = customerName,
            ShippingCostHuf = calculation.ShippingCostHuf,
            CustomsDutyHuf = calculation.CustomsDutyHuf,
            VatHuf = calculation.VatHuf,
            RegistrationFeeHuf = calculation.RegistrationFeeHuf,
            TotalEstimatedCostHuf = calculation.TotalEstimatedCostHuf,
            IsVeteranImport = calculation.IsVeteranImport,
            Status = OrderStatus.Ajanlatkeres,
            CreatedAt = DateTime.Now
        };

        _context.ImportOrders.Add(order);
        await _context.SaveChangesAsync();

        return (true, null, order);
    }

    /// <inheritdoc />
    public async Task<List<ImportOrder>> GetUserOrdersAsync(string userId)
    {
        return await _context.ImportOrders
            .AsNoTracking()
            .Include(o => o.Car)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<ImportOrder>> GetAllOrdersAsync(OrderStatus? statusFilter = null)
    {
        IQueryable<ImportOrder> query = _context.ImportOrders
            .AsNoTracking()
            .Include(o => o.Car)
            .Include(o => o.User);

        if (statusFilter.HasValue)
        {
            query = query.Where(o => o.Status == statusFilter.Value);
        }

        return await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
    {
        ImportOrder? order = await _context.ImportOrders
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
        {
            return (false, "A megadott megrendelés nem található.");
        }

        if (order.Status.IsClosed())
        {
            return (false, $"A(z) #{order.Id} megrendelés már lezárt ({order.Status.GetDisplayName()}), állapota nem módosítható.");
        }

        if (newStatus == order.Status)
        {
            return (false, $"A(z) #{order.Id} megrendelés már a kiválasztott ({newStatus.GetDisplayName()}) állapotban van.");
        }

        if (!order.Status.CanTransitionTo(newStatus))
        {
            return (false, $"Érvénytelen állapotátmenet: {order.Status.GetDisplayName()} -> {newStatus.GetDisplayName()}.");
        }

        order.Status = newStatus;
        await _context.SaveChangesAsync();

        return (true, $"A(z) #{order.Id} megrendelés állapota frissítve: {newStatus.GetDisplayName()}.");
    }

    /// <inheritdoc />
    public async Task<byte[]?> GenerateCustomsXmlAsync(int orderId)
    {
        ImportOrder? order = await _context.ImportOrders
            .AsNoTracking()
            .Include(o => o.Car)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null || order.Car is null)
        {
            return null;
        }

        decimal customsAndVatBase = order.Car.BasePriceHuf + order.ShippingCostHuf;

        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement("VamAdatlap",
                new XAttribute("generalva", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)),
                new XElement("Megrendeles",
                    new XElement("Azonosito", order.Id),
                    new XElement("Letrehozva", order.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)),
                    new XElement("AllapotKod", order.Status.ToString()),
                    new XElement("AllapotMegnevezes", order.Status.GetDisplayName())
                ),
                new XElement("Ugyfel",
                    new XElement("FelhasznaloId", order.UserId),
                    new XElement("Nev", order.CustomerName),
                    new XElement("Email", order.User?.Email ?? string.Empty)
                ),
                new XElement("Jarmu",
                    new XElement("JarmuId", order.Car.Id),
                    new XElement("Marka", order.Car.Brand),
                    new XElement("Modell", order.Car.Model),
                    new XElement("Evjarat", order.Car.Year),
                    new XElement("SzarmazasiOrszag", order.Car.OriginCountry),
                    new XElement("HengerurtartalomCm3", order.Car.EngineCc),
                    new XElement("VeterankentKezelve", order.IsVeteranImport)
                ),
                new XElement("PenzugyiBontas",
                    new XAttribute("penznem", "HUF"),
                    new XElement("KulfoldiAlapar", order.Car.BasePriceHuf.ToString("0.00", CultureInfo.InvariantCulture)),
                    new XElement("SzallitasiKoltseg", order.ShippingCostHuf.ToString("0.00", CultureInfo.InvariantCulture)),
                    new XElement("VamEsAfaAlap", customsAndVatBase.ToString("0.00", CultureInfo.InvariantCulture)),
                    new XElement("Vam", order.CustomsDutyHuf.ToString("0.00", CultureInfo.InvariantCulture)),
                    new XElement("Afa", order.VatHuf.ToString("0.00", CultureInfo.InvariantCulture)),
                    new XElement("RegisztraciosEsHonositasiDij", order.RegistrationFeeHuf.ToString("0.00", CultureInfo.InvariantCulture)),
                    new XElement("TeljesBecsultKoltseg", order.TotalEstimatedCostHuf.ToString("0.00", CultureInfo.InvariantCulture))
                )
            )
        );

        using var memoryStream = new MemoryStream();
        var writerSettings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = true
        };

        using (var xmlWriter = XmlWriter.Create(memoryStream, writerSettings))
        {
            document.Save(xmlWriter);
        }

        return memoryStream.ToArray();
    }
}
