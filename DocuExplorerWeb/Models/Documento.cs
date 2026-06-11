using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class Documento
{
    public int IdDocumento { get; set; }
    public int IdCarpeta { get; set; }
    public int IdTipoDocumento { get; set; }
    public int IdEstadoDocumento { get; set; }
    public int IdUsuarioCreador { get; set; }
    [Required, StringLength(180)]
    public string Titulo { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Descripcion { get; set; }
    [Required, StringLength(255)]
    public string NombreOriginalArchivo { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaModificacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEliminacion { get; set; }
    public bool Activo { get; set; } = true;
    public Carpeta Carpeta { get; set; } = null!;
    public TipoDocumento TipoDocumento { get; set; } = null!;
    public EstadoDocumento EstadoDocumento { get; set; } = null!;
    public Usuario UsuarioCreador { get; set; } = null!;
    public DocumentoArchivo Archivo { get; set; } = null!;
    public ICollection<DocumentoEtiqueta> DocumentoEtiquetas { get; set; } = [];
    public ICollection<HistorialDocumento> Historial { get; set; } = [];
}
