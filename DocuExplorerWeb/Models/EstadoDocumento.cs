using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class EstadoDocumento
{
    public int IdEstadoDocumento { get; set; }
    [Required, StringLength(50)]
    public string NombreEstado { get; set; } = string.Empty;
    [StringLength(250)]
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Documento> Documentos { get; set; } = [];
}
