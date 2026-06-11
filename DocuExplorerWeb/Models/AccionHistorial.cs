using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class AccionHistorial
{
    public int IdAccionHistorial { get; set; }
    [Required, StringLength(80)]
    public string NombreAccion { get; set; } = string.Empty;
    [StringLength(250)]
    public string? Descripcion { get; set; }
    public ICollection<HistorialDocumento> Historial { get; set; } = [];
}
