using DocuExplorerWeb.Models;
using DocuExplorerWeb.ViewModels;

namespace DocuExplorerWeb.Services.Interfaces;

public interface IDocumentoService
{
    Task<List<Documento>> ListarAsync(int? idCarpeta = null, bool eliminados = false);
    Task<Documento?> ObtenerAsync(int id);
    Task<Documento> CrearAsync(DocumentoCreateViewModel modelo, int idUsuario);
    Task EditarAsync(DocumentoEditViewModel modelo, int idUsuario);
    Task EliminarAsync(int id, int idUsuario);
    Task RestaurarAsync(int id, int idUsuario);
    Task<List<Documento>> BuscarAsync(DocumentoSearchViewModel filtros, int idUsuario);
    Task<(Stream Stream, string MimeType, string Nombre)> DescargarAsync(int id, int idUsuario);
}
