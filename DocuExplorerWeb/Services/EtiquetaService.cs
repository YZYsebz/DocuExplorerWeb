using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Services;

public class EtiquetaService(ApplicationDbContext db, IHistorialService historial) : IEtiquetaService
{
    public async Task<List<Etiqueta>> ListarAsync(bool incluirInactivas = false)
    {
        var query = db.Etiquetas.AsNoTracking().AsQueryable();
        if (!incluirInactivas)
            query = query.Where(x => x.Activa);
        return await query.OrderBy(x => x.NombreEtiqueta).ToListAsync();
    }

    public Task<Etiqueta?> ObtenerAsync(int id) =>
        db.Etiquetas.AsNoTracking()
            .Include(x => x.DocumentoEtiquetas)
            .ThenInclude(x => x.Documento)
            .SingleOrDefaultAsync(x => x.IdEtiqueta == id);

    public async Task CrearAsync(Etiqueta etiqueta, int idUsuario)
    {
        await ValidarNombreAsync(etiqueta.NombreEtiqueta);
        etiqueta.NombreEtiqueta = etiqueta.NombreEtiqueta.Trim();
        db.Etiquetas.Add(etiqueta);
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Crear etiqueta", idUsuario,
            $"Se creó la etiqueta '{etiqueta.NombreEtiqueta}'.", idEtiqueta: etiqueta.IdEtiqueta);
    }

    public async Task EditarAsync(Etiqueta etiqueta, int idUsuario)
    {
        var actual = await db.Etiquetas.SingleOrDefaultAsync(x => x.IdEtiqueta == etiqueta.IdEtiqueta)
            ?? throw new KeyNotFoundException("La etiqueta no existe.");
        await ValidarNombreAsync(etiqueta.NombreEtiqueta, etiqueta.IdEtiqueta);
        var anterior = $"{actual.NombreEtiqueta} | {actual.Color}";
        actual.NombreEtiqueta = etiqueta.NombreEtiqueta.Trim();
        actual.Color = etiqueta.Color;
        actual.Descripcion = etiqueta.Descripcion?.Trim();
        actual.Activa = etiqueta.Activa;
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Editar etiqueta", idUsuario,
            $"Se editó la etiqueta '{actual.NombreEtiqueta}'.", idEtiqueta: actual.IdEtiqueta,
            valorAnterior: anterior, valorNuevo: $"{actual.NombreEtiqueta} | {actual.Color}");
    }

    public async Task EliminarAsync(int id, int idUsuario)
    {
        var etiqueta = await db.Etiquetas.SingleOrDefaultAsync(x => x.IdEtiqueta == id && x.Activa)
            ?? throw new KeyNotFoundException("La etiqueta no existe.");
        if (await db.DocumentoEtiquetas.AnyAsync(x => x.IdEtiqueta == id && x.Documento.Activo))
            throw new InvalidOperationException("No se puede eliminar una etiqueta asignada a documentos activos.");
        etiqueta.Activa = false;
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Eliminar etiqueta", idUsuario,
            $"Se desactivó la etiqueta '{etiqueta.NombreEtiqueta}'.", idEtiqueta: etiqueta.IdEtiqueta);
    }

    private async Task ValidarNombreAsync(string nombre, int? excluirId = null)
    {
        var normalizado = nombre.Trim().ToLower();
        if (await db.Etiquetas.AnyAsync(x => x.NombreEtiqueta.ToLower() == normalizado &&
            (!excluirId.HasValue || x.IdEtiqueta != excluirId)))
            throw new InvalidOperationException("Ya existe una etiqueta con ese nombre.");
    }
}
