using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Services;

public class EstadoDocumentoService(ApplicationDbContext db) : IEstadoDocumentoService
{
    public Task<List<EstadoDocumento>> ListarAsync() =>
        db.EstadosDocumento.AsNoTracking().OrderBy(x => x.NombreEstado).ToListAsync();

    public Task<EstadoDocumento?> ObtenerAsync(int id) =>
        db.EstadosDocumento.AsNoTracking().SingleOrDefaultAsync(x => x.IdEstadoDocumento == id);

    public async Task CrearAsync(EstadoDocumento estado)
    {
        await ValidarNombreAsync(estado.NombreEstado);
        estado.NombreEstado = estado.NombreEstado.Trim();
        db.EstadosDocumento.Add(estado);
        await db.SaveChangesAsync();
    }

    public async Task EditarAsync(EstadoDocumento estado)
    {
        var actual = await db.EstadosDocumento.SingleOrDefaultAsync(x => x.IdEstadoDocumento == estado.IdEstadoDocumento)
            ?? throw new KeyNotFoundException("El estado no existe.");
        await ValidarNombreAsync(estado.NombreEstado, estado.IdEstadoDocumento);
        actual.NombreEstado = estado.NombreEstado.Trim();
        actual.Descripcion = estado.Descripcion?.Trim();
        actual.Activo = estado.Activo;
        await db.SaveChangesAsync();
    }

    public async Task DesactivarAsync(int id)
    {
        var estado = await db.EstadosDocumento.SingleOrDefaultAsync(x => x.IdEstadoDocumento == id)
            ?? throw new KeyNotFoundException("El estado no existe.");
        if (await db.Documentos.AnyAsync(x => x.IdEstadoDocumento == id))
            throw new InvalidOperationException("No se puede desactivar un estado con documentos relacionados.");
        estado.Activo = false;
        await db.SaveChangesAsync();
    }

    private async Task ValidarNombreAsync(string nombre, int? excluirId = null)
    {
        var normalizado = nombre.Trim().ToLower();
        if (await db.EstadosDocumento.AnyAsync(x => x.NombreEstado.ToLower() == normalizado &&
            (!excluirId.HasValue || x.IdEstadoDocumento != excluirId)))
            throw new InvalidOperationException("Ya existe un estado con ese nombre.");
    }
}
