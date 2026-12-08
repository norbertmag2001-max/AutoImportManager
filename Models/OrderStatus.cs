using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AutoImportManager.Models;

/// <summary>
/// A külföldi autóimport megrendelésének lehetséges állapotai az állapotgépben.
/// </summary>
public enum OrderStatus
{
    [Display(Name = "Ajánlatkérés")]
    Ajanlatkeres = 0,

    [Display(Name = "Beszerzés alatt")]
    BeszerzesAlatt = 1,

    [Display(Name = "Szállítás alatt")]
    SzallitasAlatt = 2,

    [Display(Name = "Vámkezelés")]
    Vamkezeles = 3,

    [Display(Name = "Átadva")]
    Atadva = 4,

    [Display(Name = "Elutasítva")]
    Elutasitva = 5
}

/// <summary>
/// Az OrderStatus állapotgép üzleti szabályait és megjelenítési segédmetódusait tartalmazó bővítményosztály.
/// </summary>
public static class OrderStatusExtensions
{
    /// <summary>
    /// Visszaadja az állapot magyar nyelvű Display nevét.
    /// </summary>
    public static string GetDisplayName(this OrderStatus status)
    {
        MemberInfo? member = typeof(OrderStatus).GetMember(status.ToString()).FirstOrDefault();
        DisplayAttribute? displayAttribute = member?.GetCustomAttribute<DisplayAttribute>();
        return displayAttribute?.Name ?? status.ToString();
    }

    /// <summary>
    /// Visszaadja az állapothoz tartozó Bootstrap 5 jelvény CSS osztályt.
    /// </summary>
    public static string GetBadgeClass(this OrderStatus status) => status switch
    {
        OrderStatus.Ajanlatkeres => "bg-secondary",
        OrderStatus.BeszerzesAlatt => "bg-info text-dark",
        OrderStatus.SzallitasAlatt => "bg-primary",
        OrderStatus.Vamkezeles => "bg-warning text-dark",
        OrderStatus.Atadva => "bg-success",
        OrderStatus.Elutasitva => "bg-danger",
        _ => "bg-dark"
    };

    /// <summary>
    /// Igaz, ha a megrendelés véglegesen lezárt állapotban van (Átadva vagy Elutasítva).
    /// </summary>
    public static bool IsClosed(this OrderStatus status) =>
        status is OrderStatus.Atadva or OrderStatus.Elutasitva;

    /// <summary>
    /// Ellenőrzi, hogy az állapotgép szabályai szerint engedélyezett-e az átmenet az új állapotba.
    /// Lezárt állapotból nincs átmenet, és nem lehetséges visszalépni korábbi munkafázisba.
    /// </summary>
    public static bool CanTransitionTo(this OrderStatus current, OrderStatus next)
    {
        if (!Enum.IsDefined(next) || current.IsClosed() || next == current)
        {
            return false;
        }

        if (next == OrderStatus.Elutasitva)
        {
            return true;
        }

        return next > current;
    }
}
