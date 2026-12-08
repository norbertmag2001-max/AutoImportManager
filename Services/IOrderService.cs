using AutoImportManager.Models;

namespace AutoImportManager.Services;

/// <summary>
/// Az import megrendelések létrehozását, lekérdezését, állapotkezelését és XML exportját végző szolgáltatás interfésze.
/// </summary>
public interface IOrderService
{
    Task<(bool Success, string? ErrorMessage, ImportOrder? Order)> CreateOrderAsync(int carId, string userId);

    Task<List<ImportOrder>> GetUserOrdersAsync(string userId);

    Task<List<ImportOrder>> GetAllOrdersAsync(OrderStatus? statusFilter = null);

    Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);

    Task<byte[]?> GenerateCustomsXmlAsync(int orderId);
}
