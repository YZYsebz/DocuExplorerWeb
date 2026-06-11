using DocuExplorerWeb.Models;

namespace DocuExplorerWeb.Services.Interfaces;

public record ArchivoGuardado(string RutaRelativa, string NombreGuardado, string Extension,
    long TamanioBytes, string Hash, string? ContenidoTexto);

public interface IArchivoStorageService
{
    Task<ArchivoGuardado> GuardarAsync(IFormFile archivo, TipoDocumento tipo);
    Task<Stream> AbrirLecturaAsync(string rutaRelativa);
    Task EliminarAsync(string rutaRelativa);
}
