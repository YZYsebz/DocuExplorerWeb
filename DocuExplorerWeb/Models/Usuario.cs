using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    [Required, StringLength(100)]
    public string NombreUsuario { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)]
    public string Correo { get; set; } = string.Empty;
    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;
    public Rol Rol { get; set; } = null!;
    public ICollection<Carpeta> CarpetasCreadas { get; set; } = [];
    public ICollection<Documento> DocumentosCreados { get; set; } = [];
    public ICollection<HistorialDocumento> Historial { get; set; } = [];
}
