using DocuExplorerWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DocuExplorerWeb.ViewModels;

public class HistorialSearchViewModel
{
    public int? IdUsuario { get; set; }
    public int? IdAccionHistorial { get; set; }
    public int? IdDocumento { get; set; }
    public DateTime? FechaInicial { get; set; }
    public DateTime? FechaFinal { get; set; }
    public IEnumerable<SelectListItem> Usuarios { get; set; } = [];
    public IEnumerable<SelectListItem> Acciones { get; set; } = [];
    public IEnumerable<SelectListItem> Documentos { get; set; } = [];
    public IEnumerable<HistorialDocumento> Resultados { get; set; } = [];
}
