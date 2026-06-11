using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress, Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;
    [Display(Name = "Recordarme")]
    public bool Recordarme { get; set; }
}
