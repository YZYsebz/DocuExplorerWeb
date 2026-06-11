using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class Carpeta
{
    public int IdCarpeta { get; set; }
    public int? IdCarpetaPadre { get; set; }
    public int IdUsuarioCreador { get; set; }
    [Required, StringLength(120)]
    public string NombreCarpeta { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaModificacion { get; set; } = DateTime.UtcNow;
    public bool Activa { get; set; } = true;
    public Carpeta? CarpetaPadre { get; set; }
    public Usuario UsuarioCreador { get; set; } = null!;
    public ICollection<Carpeta> Subcarpetas { get; set; } = [];
    public ICollection<Documento> Documentos { get; set; } = [];
    public ICollection<HistorialDocumento> Historial { get; set; } = [];
}
