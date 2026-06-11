using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using DocuExplorerWeb.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Services;

public class CarpetaService(ApplicationDbContext db, IHistorialService historial) : ICarpetaService
{
    public async Task<List<Carpeta>> ListarAsync(bool incluirInactivas = false)
    {
        var query = db.Carpetas.AsNoTracking()
            .Include(x => x.CarpetaPadre)
            .Include(x => x.UsuarioCreador)
            .AsQueryable();
        if (!incluirInactivas)
            query = query.Where(x => x.Activa);
        return await query.OrderBy(x => x.NombreCarpeta).ToListAsync();
    }

    public Task<Carpeta?> ObtenerAsync(int id) =>
        db.Carpetas.AsNoTracking()
            .Include(x => x.CarpetaPadre)
            .Include(x => x.UsuarioCreador)
            .Include(x => x.Subcarpetas.Where(s => s.Activa))
            .Include(x => x.Documentos.Where(d => d.Activo))
            .SingleOrDefaultAsync(x => x.IdCarpeta == id);

    public async Task CrearAsync(CarpetaCreateViewModel modelo, int idUsuario)
    {
        await ValidarNombreAsync(modelo.NombreCarpeta, modelo.IdCarpetaPadre);
        if (modelo.IdCarpetaPadre.HasValue &&
            !await db.Carpetas.AnyAsync(x => x.IdCarpeta == modelo.IdCarpetaPadre && x.Activa))
            throw new InvalidOperationException("La carpeta padre no existe o está inactiva.");

        var carpeta = new Carpeta
        {
            NombreCarpeta = modelo.NombreCarpeta.Trim(),
            Descripcion = modelo.Descripcion?.Trim(),
            IdCarpetaPadre = modelo.IdCarpetaPadre,
            IdUsuarioCreador = idUsuario
        };
        db.Carpetas.Add(carpeta);
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Crear carpeta", idUsuario,
            $"Se creó la carpeta '{carpeta.NombreCarpeta}'.", idCarpeta: carpeta.IdCarpeta);
    }

    public async Task EditarAsync(CarpetaEditViewModel modelo, int idUsuario)
    {
        var carpeta = await db.Carpetas.SingleOrDefaultAsync(x => x.IdCarpeta == modelo.IdCarpeta && x.Activa)
            ?? throw new KeyNotFoundException("La carpeta no existe.");
        await ValidarJerarquiaAsync(modelo.IdCarpeta, modelo.IdCarpetaPadre);
        await ValidarNombreAsync(modelo.NombreCarpeta, modelo.IdCarpetaPadre, modelo.IdCarpeta);

        var anterior = $"{carpeta.NombreCarpeta} | Padre: {carpeta.IdCarpetaPadre}";
        carpeta.NombreCarpeta = modelo.NombreCarpeta.Trim();
        carpeta.Descripcion = modelo.Descripcion?.Trim();
        carpeta.IdCarpetaPadre = modelo.IdCarpetaPadre;
        carpeta.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Editar carpeta", idUsuario,
            $"Se editó la carpeta '{carpeta.NombreCarpeta}'.", idCarpeta: carpeta.IdCarpeta,
            valorAnterior: anterior,
            valorNuevo: $"{carpeta.NombreCarpeta} | Padre: {carpeta.IdCarpetaPadre}");
    }

    public async Task EliminarAsync(int id, int idUsuario)
    {
        var carpeta = await db.Carpetas.SingleOrDefaultAsync(x => x.IdCarpeta == id && x.Activa)
            ?? throw new KeyNotFoundException("La carpeta no existe.");
        if (await db.Documentos.AnyAsync(x => x.IdCarpeta == id && x.Activo))
            throw new InvalidOperationException("No se puede eliminar una carpeta con documentos activos.");
        if (await db.Carpetas.AnyAsync(x => x.IdCarpetaPadre == id && x.Activa))
            throw new InvalidOperationException("No se puede eliminar una carpeta con subcarpetas activas.");

        carpeta.Activa = false;
        carpeta.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Eliminar carpeta", idUsuario,
            $"Se desactivó la carpeta '{carpeta.NombreCarpeta}'.", idCarpeta: carpeta.IdCarpeta);
    }

    public async Task ValidarJerarquiaAsync(int idCarpeta, int? idPadre)
    {
        if (!idPadre.HasValue)
            return;
        if (idCarpeta == idPadre)
            throw new InvalidOperationException("Una carpeta no puede ser su propia carpeta padre.");

        var actual = idPadre;
        while (actual.HasValue)
        {
            if (actual == idCarpeta)
                throw new InvalidOperationException("La selección crearía una referencia circular.");
            actual = await db.Carpetas.Where(x => x.IdCarpeta == actual)
                .Select(x => x.IdCarpetaPadre).SingleOrDefaultAsync();
        }
    }

    private async Task ValidarNombreAsync(string nombre, int? idPadre, int? excluirId = null)
    {
        var normalizado = nombre.Trim().ToLower();
        var existe = await db.Carpetas.AnyAsync(x => x.Activa &&
            x.IdCarpetaPadre == idPadre &&
            x.NombreCarpeta.ToLower() == normalizado &&
            (!excluirId.HasValue || x.IdCarpeta != excluirId));
        if (existe)
            throw new InvalidOperationException("Ya existe una carpeta con ese nombre en la misma ubicación.");
    }
}
