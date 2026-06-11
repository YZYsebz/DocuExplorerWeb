using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Services;

public class TipoDocumentoService(ApplicationDbContext db) : ITipoDocumentoService
{
    public Task<List<TipoDocumento>> ListarAsync() =>
        db.TiposDocumento.AsNoTracking().OrderBy(x => x.NombreTipo).ToListAsync();

    public Task<TipoDocumento?> ObtenerAsync(int id) =>
        db.TiposDocumento.AsNoTracking().SingleOrDefaultAsync(x => x.IdTipoDocumento == id);

    public async Task CrearAsync(TipoDocumento tipo)
    {
        Normalizar(tipo);
        await ValidarExtensionAsync(tipo.Extension);
        db.TiposDocumento.Add(tipo);
        await db.SaveChangesAsync();
    }

    public async Task EditarAsync(TipoDocumento tipo)
    {
        var actual = await db.TiposDocumento.SingleOrDefaultAsync(x => x.IdTipoDocumento == tipo.IdTipoDocumento)
            ?? throw new KeyNotFoundException("El tipo de documento no existe.");
        Normalizar(tipo);
        await ValidarExtensionAsync(tipo.Extension, tipo.IdTipoDocumento);
        actual.NombreTipo = tipo.NombreTipo;
        actual.Extension = tipo.Extension;
        actual.MimeType = tipo.MimeType;
        actual.Icono = tipo.Icono;
        actual.Activo = tipo.Activo;
        await db.SaveChangesAsync();
    }

    public async Task DesactivarAsync(int id)
    {
        var tipo = await db.TiposDocumento.SingleOrDefaultAsync(x => x.IdTipoDocumento == id)
            ?? throw new KeyNotFoundException("El tipo de documento no existe.");
        tipo.Activo = false;
        await db.SaveChangesAsync();
    }

    private async Task ValidarExtensionAsync(string extension, int? excluirId = null)
    {
        if (!extension.StartsWith('.'))
            throw new InvalidOperationException("La extensión debe comenzar con punto.");
        if (await db.TiposDocumento.AnyAsync(x => x.Extension == extension &&
            (!excluirId.HasValue || x.IdTipoDocumento != excluirId)))
            throw new InvalidOperationException("La extensión ya está registrada.");
    }

    private static void Normalizar(TipoDocumento tipo)
    {
        tipo.NombreTipo = tipo.NombreTipo.Trim();
        tipo.Extension = tipo.Extension.Trim().ToLowerInvariant();
        tipo.MimeType = tipo.MimeType.Trim().ToLowerInvariant();
        tipo.Icono = tipo.Icono?.Trim();
    }
}
