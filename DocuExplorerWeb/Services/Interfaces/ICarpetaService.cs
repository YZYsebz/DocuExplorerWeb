using DocuExplorerWeb.Models;
using DocuExplorerWeb.ViewModels;

namespace DocuExplorerWeb.Services.Interfaces;

public interface ICarpetaService
{
    Task<List<Carpeta>> ListarAsync(bool incluirInactivas = false);
    Task<Carpeta?> ObtenerAsync(int id);
    Task CrearAsync(CarpetaCreateViewModel modelo, int idUsuario);
    Task EditarAsync(CarpetaEditViewModel modelo, int idUsuario);
    Task EliminarAsync(int id, int idUsuario);
    Task ValidarJerarquiaAsync(int idCarpeta, int? idPadre);
}
