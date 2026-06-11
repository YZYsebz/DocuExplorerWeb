using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class Etiqueta
{
    public int IdEtiqueta { get; set; }
    [Required, StringLength(80)]
    public string NombreEtiqueta { get; set; } = string.Empty;
    [StringLength(20)]
    public string? Color { get; set; }
    [StringLength(300)]
    public string? Descripcion { get; set; }
    public bool Activa { get; set; } = true;
    public ICollection<DocumentoEtiqueta> DocumentoEtiquetas { get; set; } = [];
    public ICollection<HistorialDocumento> Historial { get; set; } = [];
}
