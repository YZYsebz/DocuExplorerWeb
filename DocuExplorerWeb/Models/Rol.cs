using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class Rol
{
    public int IdRol { get; set; }
    [Required, StringLength(50)]
    public string NombreRol { get; set; } = string.Empty;
    [StringLength(250)]
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Usuario> Usuarios { get; set; } = [];
}
