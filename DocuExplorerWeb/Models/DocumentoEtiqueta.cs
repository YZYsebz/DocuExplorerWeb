namespace DocuExplorerWeb.Models;

public class DocumentoEtiqueta
{
    public int IdDocumento { get; set; }
    public int IdEtiqueta { get; set; }
    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
    public Documento Documento { get; set; } = null!;
    public Etiqueta Etiqueta { get; set; } = null!;
}
