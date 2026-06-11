using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class HistorialDocumento
{
    public int IdHistorial { get; set; }
    public int IdUsuario { get; set; }
    public int? IdDocumento { get; set; }
    public int? IdCarpeta { get; set; }
    public int? IdEtiqueta { get; set; }
    public int IdAccionHistorial { get; set; }
    public DateTime FechaAccion { get; set; } = DateTime.UtcNow;
    [Required, StringLength(1000)]
    public string DescripcionAccion { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public Documento? Documento { get; set; }
    public Carpeta? Carpeta { get; set; }
    public Etiqueta? Etiqueta { get; set; }
    public AccionHistorial AccionHistorial { get; set; } = null!;
}
