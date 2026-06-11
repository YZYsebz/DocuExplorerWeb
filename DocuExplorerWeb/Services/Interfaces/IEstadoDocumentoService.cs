using DocuExplorerWeb.Models;

namespace DocuExplorerWeb.Services.Interfaces;

public interface IEstadoDocumentoService
{
    Task<List<EstadoDocumento>> ListarAsync();
    Task<EstadoDocumento?> ObtenerAsync(int id);
    Task CrearAsync(EstadoDocumento estado);
    Task EditarAsync(EstadoDocumento estado);
    Task DesactivarAsync(int id);
}
