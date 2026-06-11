using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using DocuExplorerWeb.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Services;

public class DocumentoService(
    ApplicationDbContext db,
    IArchivoStorageService storage,
    IHistorialService historial) : IDocumentoService
{
    public async Task<List<Documento>> ListarAsync(int? idCarpeta = null, bool eliminados = false)
    {
        var query = ConsultaCompleta().AsNoTracking();
        query = eliminados
            ? query.Where(x => x.EstadoDocumento.NombreEstado == "Eliminado")
            : query.Where(x => x.EstadoDocumento.NombreEstado != "Eliminado");
        if (idCarpeta.HasValue)
            query = query.Where(x => x.IdCarpeta == idCarpeta);
        return await query.OrderByDescending(x => x.FechaModificacion).ToListAsync();
    }

    public Task<Documento?> ObtenerAsync(int id) =>
        ConsultaCompleta().AsNoTracking()
            .Include(x => x.Historial.OrderByDescending(h => h.FechaAccion))
                .ThenInclude(x => x.AccionHistorial)
            .SingleOrDefaultAsync(x => x.IdDocumento == id);

    public async Task<Documento> CrearAsync(DocumentoCreateViewModel modelo, int idUsuario)
    {
        if (modelo.Archivo is null)
            throw new InvalidOperationException("Debe seleccionar un archivo.");
        var carpeta = await db.Carpetas.SingleOrDefaultAsync(x => x.IdCarpeta == modelo.IdCarpeta && x.Activa)
            ?? throw new InvalidOperationException("La carpeta seleccionada no existe.");
        await ValidarTituloAsync(modelo.Titulo, modelo.IdCarpeta);

        var extension = Path.GetExtension(modelo.Archivo.FileName).ToLowerInvariant();
        var tipo = await db.TiposDocumento.SingleOrDefaultAsync(x => x.Extension == extension && x.Activo)
            ?? throw new InvalidOperationException("El tipo de documento no está registrado o está inactivo.");
        var etiquetas = await CargarEtiquetasValidasAsync(modelo.EtiquetasSeleccionadas);

        ArchivoGuardado? guardado = null;
        await using var transaccion = await db.Database.BeginTransactionAsync();
        try
        {
            guardado = await storage.GuardarAsync(modelo.Archivo, tipo);
            var estadoActivo = await ObtenerEstadoAsync("Activo");
            var documento = new Documento
            {
                IdCarpeta = carpeta.IdCarpeta,
                IdTipoDocumento = tipo.IdTipoDocumento,
                IdEstadoDocumento = estadoActivo.IdEstadoDocumento,
                IdUsuarioCreador = idUsuario,
                Titulo = modelo.Titulo.Trim(),
                Descripcion = modelo.Descripcion?.Trim(),
                NombreOriginalArchivo = Path.GetFileName(modelo.Archivo.FileName)
            };
            db.Documentos.Add(documento);
            await db.SaveChangesAsync();

            db.DocumentoArchivos.Add(new DocumentoArchivo
            {
                IdDocumento = documento.IdDocumento,
                RutaFisica = guardado.RutaRelativa,
                NombreGuardado = guardado.NombreGuardado,
                Extension = guardado.Extension,
                TamanioBytes = guardado.TamanioBytes,
                HashArchivo = guardado.Hash,
                ContenidoTextoExtraido = guardado.ContenidoTexto
            });
            db.DocumentoEtiquetas.AddRange(etiquetas.Select(x => new DocumentoEtiqueta
            {
                IdDocumento = documento.IdDocumento,
                IdEtiqueta = x.IdEtiqueta
            }));
            await db.SaveChangesAsync();
            await historial.RegistrarAsync("Crear documento", idUsuario,
                $"Se creó el documento '{documento.Titulo}' en '{carpeta.NombreCarpeta}'.",
                idDocumento: documento.IdDocumento, idCarpeta: documento.IdCarpeta);
            await transaccion.CommitAsync();
            return documento;
        }
        catch
        {
            await transaccion.RollbackAsync();
            if (guardado is not null)
                await storage.EliminarAsync(guardado.RutaRelativa);
            throw;
        }
    }

    public async Task EditarAsync(DocumentoEditViewModel modelo, int idUsuario)
    {
        var documento = await db.Documentos.Include(x => x.DocumentoEtiquetas)
            .SingleOrDefaultAsync(x => x.IdDocumento == modelo.IdDocumento && x.Activo)
            ?? throw new KeyNotFoundException("El documento no existe o está eliminado.");
        if (!await db.Carpetas.AnyAsync(x => x.IdCarpeta == modelo.IdCarpeta && x.Activa))
            throw new InvalidOperationException("La carpeta seleccionada no existe.");
        var estado = await db.EstadosDocumento.SingleOrDefaultAsync(x =>
            x.IdEstadoDocumento == modelo.IdEstadoDocumento && x.Activo &&
            (x.NombreEstado == "Activo" || x.NombreEstado == "Archivado"))
            ?? throw new InvalidOperationException("Solo se puede cambiar entre Activo y Archivado.");
        await ValidarTituloAsync(modelo.Titulo, modelo.IdCarpeta, modelo.IdDocumento);
        var etiquetas = await CargarEtiquetasValidasAsync(modelo.EtiquetasSeleccionadas);

        var anterior = $"{documento.Titulo} | Carpeta: {documento.IdCarpeta} | Estado: {documento.IdEstadoDocumento}";
        documento.Titulo = modelo.Titulo.Trim();
        documento.Descripcion = modelo.Descripcion?.Trim();
        documento.IdCarpeta = modelo.IdCarpeta;
        documento.IdEstadoDocumento = estado.IdEstadoDocumento;
        documento.FechaModificacion = DateTime.UtcNow;
        db.DocumentoEtiquetas.RemoveRange(documento.DocumentoEtiquetas);
        db.DocumentoEtiquetas.AddRange(etiquetas.Select(x => new DocumentoEtiqueta
        {
            IdDocumento = documento.IdDocumento,
            IdEtiqueta = x.IdEtiqueta
        }));
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Editar documento", idUsuario,
            $"Se editó el documento '{documento.Titulo}'.", idDocumento: documento.IdDocumento,
            idCarpeta: documento.IdCarpeta, valorAnterior: anterior,
            valorNuevo: $"{documento.Titulo} | Carpeta: {documento.IdCarpeta} | Estado: {documento.IdEstadoDocumento}");
    }

    public async Task EliminarAsync(int id, int idUsuario)
    {
        var documento = await db.Documentos.SingleOrDefaultAsync(x => x.IdDocumento == id && x.Activo)
            ?? throw new KeyNotFoundException("El documento no existe.");
        var eliminado = await ObtenerEstadoAsync("Eliminado");
        documento.IdEstadoDocumento = eliminado.IdEstadoDocumento;
        documento.Activo = false;
        documento.FechaEliminacion = DateTime.UtcNow;
        documento.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Eliminar documento", idUsuario,
            $"Se envió '{documento.Titulo}' a la papelera.", idDocumento: documento.IdDocumento,
            idCarpeta: documento.IdCarpeta);
    }

    public async Task RestaurarAsync(int id, int idUsuario)
    {
        var documento = await db.Documentos.SingleOrDefaultAsync(x => x.IdDocumento == id && !x.Activo)
            ?? throw new KeyNotFoundException("El documento no se encuentra en la papelera.");
        await ValidarTituloAsync(documento.Titulo, documento.IdCarpeta, documento.IdDocumento);
        var activo = await ObtenerEstadoAsync("Activo");
        documento.IdEstadoDocumento = activo.IdEstadoDocumento;
        documento.Activo = true;
        documento.FechaEliminacion = null;
        documento.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await historial.RegistrarAsync("Restaurar documento", idUsuario,
            $"Se restauró el documento '{documento.Titulo}'.", idDocumento: documento.IdDocumento,
            idCarpeta: documento.IdCarpeta);
    }

    public async Task<List<Documento>> BuscarAsync(DocumentoSearchViewModel filtros, int idUsuario)
    {
        var query = ConsultaCompleta().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtros.Texto))
            query = query.Where(x => x.Titulo.Contains(filtros.Texto));
        if (filtros.IdTipoDocumento.HasValue)
            query = query.Where(x => x.IdTipoDocumento == filtros.IdTipoDocumento);
        if (filtros.IdCarpeta.HasValue)
            query = query.Where(x => x.IdCarpeta == filtros.IdCarpeta);
        if (filtros.IdEtiqueta.HasValue)
            query = query.Where(x => x.DocumentoEtiquetas.Any(e => e.IdEtiqueta == filtros.IdEtiqueta));
        if (filtros.IdEstadoDocumento.HasValue)
            query = query.Where(x => x.IdEstadoDocumento == filtros.IdEstadoDocumento);
        if (filtros.IdUsuarioCreador.HasValue)
            query = query.Where(x => x.IdUsuarioCreador == filtros.IdUsuarioCreador);
        if (filtros.FechaInicial.HasValue)
            query = query.Where(x => x.FechaCreacion >= filtros.FechaInicial.Value.Date);
        if (filtros.FechaFinal.HasValue)
        {
            var fin = filtros.FechaFinal.Value.Date.AddDays(1);
            query = query.Where(x => x.FechaCreacion < fin);
        }

        var resultados = await query.OrderByDescending(x => x.FechaModificacion).ToListAsync();
        await historial.RegistrarAsync("Buscar documento", idUsuario,
            $"Búsqueda avanzada ejecutada. Resultados: {resultados.Count}.");
        return resultados;
    }

    public async Task<(Stream Stream, string MimeType, string Nombre)> DescargarAsync(int id, int idUsuario)
    {
        var documento = await db.Documentos.Include(x => x.Archivo).Include(x => x.TipoDocumento)
            .SingleOrDefaultAsync(x => x.IdDocumento == id && x.Activo)
            ?? throw new KeyNotFoundException("El documento no existe o está eliminado.");
        var stream = await storage.AbrirLecturaAsync(documento.Archivo.RutaFisica);
        await historial.RegistrarAsync("Descargar documento", idUsuario,
            $"Se descargó el documento '{documento.Titulo}'.", idDocumento: documento.IdDocumento,
            idCarpeta: documento.IdCarpeta);
        return (stream, documento.TipoDocumento.MimeType, documento.NombreOriginalArchivo);
    }

    private IQueryable<Documento> ConsultaCompleta() =>
        db.Documentos
            .Include(x => x.Carpeta)
            .Include(x => x.TipoDocumento)
            .Include(x => x.EstadoDocumento)
            .Include(x => x.UsuarioCreador)
            .Include(x => x.Archivo)
            .Include(x => x.DocumentoEtiquetas)
                .ThenInclude(x => x.Etiqueta);

    private async Task ValidarTituloAsync(string titulo, int idCarpeta, int? excluirId = null)
    {
        var normalizado = titulo.Trim().ToLower();
        if (await db.Documentos.AnyAsync(x => x.Activo && x.IdCarpeta == idCarpeta &&
            x.Titulo.ToLower() == normalizado && (!excluirId.HasValue || x.IdDocumento != excluirId)))
            throw new InvalidOperationException("Ya existe un documento activo con ese título en la carpeta.");
    }

    private async Task<List<Etiqueta>> CargarEtiquetasValidasAsync(IEnumerable<int> ids)
    {
        var distintos = ids.Distinct().ToList();
        var etiquetas = await db.Etiquetas.Where(x => distintos.Contains(x.IdEtiqueta) && x.Activa).ToListAsync();
        if (etiquetas.Count != distintos.Count)
            throw new InvalidOperationException("Una o más etiquetas seleccionadas no existen o están inactivas.");
        return etiquetas;
    }

    private Task<EstadoDocumento> ObtenerEstadoAsync(string nombre) =>
        db.EstadosDocumento.SingleAsync(x => x.NombreEstado == nombre && x.Activo);
}
