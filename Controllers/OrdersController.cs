using System.Security.Claims;
using AutoImportManager.Models;
using AutoImportManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoImportManager.Controllers;

/// <summary>
/// A megrendelések leadását, az ügyfelek saját rendeléseit és az adminisztrátori státuszkezelést kiszolgáló vezérlő.
/// </summary>
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Új import megrendelés leadása a bejelentkezett felhasználó által, szerveroldali árszámítással.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(int carId)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var (success, errorMessage, _) = await _orderService.CreateOrderAsync(carId, userId);

        if (!success)
        {
            TempData["ErrorMessage"] = errorMessage ?? "A megrendelés rögzítése sikertelen volt.";
            return RedirectToAction("Details", "Cars", new { id = carId });
        }

        TempData["SuccessMessage"] = "Megrendelése sikeresen rögzítve lett (Ajánlatkérés státuszban).";
        return RedirectToAction(nameof(MyOrders));
    }

    /// <summary>
    /// A bejelentkezett felhasználó saját megrendeléseinek listázása.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        List<ImportOrder> orders = await _orderService.GetUserOrdersAsync(userId);
        return View(orders);
    }

    /// <summary>
    /// Adminisztrátori felület az összes megrendelés áttekintéséhez és státusz szerinti szűréséhez.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manage(OrderStatus? status = null)
    {
        List<ImportOrder> orders = await _orderService.GetAllOrdersAsync(status);
        ViewBag.SelectedStatus = status;
        return View(orders);
    }

    /// <summary>
    /// Megrendelés státuszának módosítása az állapotgép szabályainak betartásával (csak Admin).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus, OrderStatus? filterStatus = null)
    {
        var (success, message) = await _orderService.UpdateOrderStatusAsync(id, newStatus);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

        return RedirectToAction(nameof(Manage), new { status = filterStatus });
    }

    /// <summary>
    /// Letölthető XML vámadatlap generálása egy adott megrendeléshez (csak Admin).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ExportXml(int id)
    {
        byte[]? xmlBytes = await _orderService.GenerateCustomsXmlAsync(id);
        if (xmlBytes is null)
        {
            return NotFound();
        }

        return File(xmlBytes, "application/xml", $"vam_adatlap_{id}.xml");
    }
}
