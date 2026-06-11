using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class DocumentoArchivo
{
    public int IdDocumentoArchivo { get; set; }
    public int IdDocumento { get; set; }
    [Required, StringLength(500)]
    public string RutaFisica { get; set; } = string.Empty;
    [Required, StringLength(255)]
    public string NombreGuardado { get; set; } = string.Empty;
    [Required, StringLength(10)]
    public string Extension { get; set; } = string.Empty;
    public long TamanioBytes { get; set; }
    [Required, StringLength(64)]
    public string HashArchivo { get; set; } = string.Empty;
    public DateTime FechaCarga { get; set; } = DateTime.UtcNow;
    public string? ContenidoTextoExtraido { get; set; }
    public Documento Documento { get; set; } = null!;
}
