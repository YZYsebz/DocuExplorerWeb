using DocuExplorerWeb.Models;

namespace DocuExplorerWeb.Services.Interfaces;

public interface ITipoDocumentoService
{
    Task<List<TipoDocumento>> ListarAsync();
    Task<TipoDocumento?> ObtenerAsync(int id);
    Task CrearAsync(TipoDocumento tipo);
    Task EditarAsync(TipoDocumento tipo);
    Task DesactivarAsync(int id);
}
