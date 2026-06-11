using DocuExplorerWeb.Models;

namespace DocuExplorerWeb.Services.Interfaces;

public interface IEtiquetaService
{
    Task<List<Etiqueta>> ListarAsync(bool incluirInactivas = false);
    Task<Etiqueta?> ObtenerAsync(int id);
    Task CrearAsync(Etiqueta etiqueta, int idUsuario);
    Task EditarAsync(Etiqueta etiqueta, int idUsuario);
    Task EliminarAsync(int id, int idUsuario);
}
