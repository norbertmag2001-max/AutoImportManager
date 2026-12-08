using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AutoImportManager.Models;

/// <summary>
/// Az alkalmazás ASP.NET Core Identity felhasználója kiegészítő profiladatokkal.
/// </summary>
public class AppUser : IdentityUser
{
    [Required(ErrorMessage = "A teljes név megadása kötelező.")]
    [StringLength(150, ErrorMessage = "A teljes név legfeljebb 150 karakter lehet.")]
    [Display(Name = "Teljes név")]
    public string FullName { get; set; } = "";

    // Navigációs property a felhasználó által leadott import megrendelésekhez
    public List<ImportOrder> Orders { get; set; } = new();
}
