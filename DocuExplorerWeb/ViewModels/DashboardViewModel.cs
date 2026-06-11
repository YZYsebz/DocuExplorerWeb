using DocuExplorerWeb.Models;

namespace DocuExplorerWeb.ViewModels;

public class DashboardViewModel
{
    public int DocumentosActivos { get; set; }
    public int CarpetasActivas { get; set; }
    public int DocumentosEliminados { get; set; }
    public int EtiquetasActivas { get; set; }
    public IReadOnlyList<Documento> DocumentosRecientes { get; set; } = [];
    public IReadOnlyList<HistorialDocumento> AccionesRecientes { get; set; } = [];
}
