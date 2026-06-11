using DocuExplorerWeb.Models;

namespace DocuExplorerWeb.Services.Interfaces;

public interface IHistorialService
{
    Task RegistrarAsync(string accion, int idUsuario, string descripcion,
        int? idDocumento = null, int? idCarpeta = null, int? idEtiqueta = null,
        string? valorAnterior = null, string? valorNuevo = null);
    IQueryable<HistorialDocumento> Consultar();
}
