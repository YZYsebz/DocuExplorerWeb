using System.ComponentModel.DataAnnotations;

namespace DocuExplorerWeb.Models;

public class TipoDocumento
{
    public int IdTipoDocumento { get; set; }
    [Required, StringLength(80)]
    public string NombreTipo { get; set; } = string.Empty;
    [Required, StringLength(10)]
    [RegularExpression(@"^\.[a-zA-Z0-9]+$", ErrorMessage = "La extensión debe comenzar con punto.")]
    public string Extension { get; set; } = string.Empty;
    [Required, StringLength(150)]
    public string MimeType { get; set; } = string.Empty;
    [StringLength(50)]
    public string? Icono { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Documento> Documentos { get; set; } = [];
}
