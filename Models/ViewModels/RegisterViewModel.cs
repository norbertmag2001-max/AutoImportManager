using System.ComponentModel.DataAnnotations;

namespace AutoImportManager.Models.ViewModels;

/// <summary>
/// A regisztrációs űrlap adatai, beleértve a teljes nevet és a jelszó megerősítését.
/// </summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "A teljes név megadása kötelező.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "A teljes név 2 és 150 karakter között lehet.")]
    [Display(Name = "Teljes név")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Az e-mail cím megadása kötelező.")]
    [EmailAddress(ErrorMessage = "Érvénytelen e-mail cím formátum.")]
    [Display(Name = "E-mail cím")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A jelszó megadása kötelező.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A jelszónak legalább 8 karakter hosszúnak kell lennie.")]
    [DataType(DataType.Password)]
    [Display(Name = "Jelszó")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "A jelszó megerősítése kötelező.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "A két jelszó nem egyezik meg.")]
    [Display(Name = "Jelszó megerősítése")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
