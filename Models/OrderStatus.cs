using System.ComponentModel.DataAnnotations;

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
